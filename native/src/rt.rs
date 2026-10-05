#![allow(non_camel_case_types)]

use std::any::Any;
use std::ffi::c_void;
use std::future::Future;
use std::panic::AssertUnwindSafe;
use std::sync::LazyLock;
use std::sync::atomic::{AtomicPtr, Ordering};

use futures_util::FutureExt;

use crate::ffi::awiroh_String;

pub static RUNTIME: LazyLock<tokio::runtime::Runtime> = LazyLock::new(|| {
    tokio::runtime::Builder::new_multi_thread()
        .enable_all()
        .thread_name("awiroh")
        .build()
        .expect("failed to start the tokio runtime")
});

pub type PanicHandler = unsafe extern "C" fn(message: *const awiroh_String);

static PANIC_HANDLER: AtomicPtr<c_void> = AtomicPtr::new(std::ptr::null_mut());

#[unsafe(no_mangle)]
pub extern "C" fn awiroh_set_panic_handler(handler: PanicHandler) {
    PANIC_HANDLER.store(handler as *mut c_void, Ordering::SeqCst);
    crate::ffi::epoch();
}

fn panic_message(p: Box<dyn Any + Send>) -> awiroh_String {
    let s = if let Some(s) = p.downcast_ref::<&str>() {
        (*s).to_owned()
    } else if let Some(s) = p.downcast_ref::<String>() {
        s.clone()
    } else {
        "panic".to_owned()
    };
    awiroh_String::new(s)
}

fn report_panic(p: Box<dyn Any + Send>) {
    let message = panic_message(p);
    let handler = PANIC_HANDLER.load(Ordering::SeqCst);
    if !handler.is_null() {
        let handler: PanicHandler = unsafe { std::mem::transmute(handler) };
        unsafe { handler(&message) };
    }
}

pub fn sync<R>(f: impl FnOnce() -> R) -> R {
    let _guard = RUNTIME.enter();
    match std::panic::catch_unwind(AssertUnwindSafe(f)) {
        Ok(r) => r,
        Err(p) => {
            report_panic(p);
            unsafe { std::mem::MaybeUninit::zeroed().assume_init() }
        }
    }
}

pub const AWIROH_COMPLETED: u32 = 0;
pub const AWIROH_CANCELLED: u32 = 1;
pub const AWIROH_PANICKED: u32 = 2;

pub type Callback =
    unsafe extern "C" fn(user: *mut c_void, status: u32, result: *mut c_void, panic: *const awiroh_String);

pub struct awiroh_Task {
    abort: tokio::task::AbortHandle,
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Task_abort(task: *mut awiroh_Task) {
    unsafe { (*task).abort.abort() };
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Task_free(task: *mut awiroh_Task) {
    unsafe { drop(Box::from_raw(task)) };
}

struct Completion {
    cb: Callback,
    user: SendPtr<c_void>,
    done: bool,
}

impl Completion {
    fn finish(mut self, status: u32, result: *mut c_void, panic: *const awiroh_String) {
        self.done = true;
        unsafe { (self.cb)(self.user.0, status, result, panic) };
    }
}

impl Drop for Completion {
    fn drop(&mut self) {
        if !self.done {
            unsafe { (self.cb)(self.user.0, AWIROH_CANCELLED, std::ptr::null_mut(), std::ptr::null()) };
        }
    }
}

pub fn spawn<T: 'static>(
    cb: Callback,
    user: *mut c_void,
    fut: impl Future<Output = T> + Send + 'static,
) -> *mut awiroh_Task {
    let completion = Completion {
        cb,
        user: SendPtr(user),
        done: false,
    };
    let handle = RUNTIME.spawn(async move {
        match AssertUnwindSafe(fut).catch_unwind().await {
            Ok(mut v) => completion.finish(AWIROH_COMPLETED, &mut v as *mut T as *mut c_void, std::ptr::null()),
            Err(p) => {
                let message = panic_message(p);
                completion.finish(AWIROH_PANICKED, std::ptr::null_mut(), &message);
            }
        }
    });
    Box::into_raw(Box::new(awiroh_Task {
        abort: handle.abort_handle(),
    }))
}

pub struct SendPtr<T>(pub *mut T);

unsafe impl<T> Send for SendPtr<T> {}
unsafe impl<T> Sync for SendPtr<T> {}

impl<T> SendPtr<T> {
    pub fn get(self) -> *mut T {
        self.0
    }
}

impl<T> Clone for SendPtr<T> {
    fn clone(&self) -> Self {
        *self
    }
}

impl<T> Copy for SendPtr<T> {}

struct U32Capture(u32);

impl std::hash::Hasher for U32Capture {
    fn finish(&self) -> u64 {
        0
    }

    fn write(&mut self, _: &[u8]) {
        panic!("unexpected write");
    }

    fn write_u32(&mut self, v: u32) {
        self.0 = v;
    }
}

pub fn path_id_u32(p: iroh::endpoint::PathId) -> u32 {
    use std::hash::Hash;
    let mut h = U32Capture(0);
    p.hash(&mut h);
    h.0
}
