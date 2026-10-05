use std::ffi::c_void;
use std::sync::OnceLock;

use tokio::sync::oneshot;

use crate::ffi::awiroh_String;

pub type TokenFn = unsafe extern "C" fn(*mut c_void);

static CANCEL: OnceLock<TokenFn> = OnceLock::new();
static RELEASE: OnceLock<TokenFn> = OnceLock::new();

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_set_callback_handlers(cancel: TokenFn, release: TokenFn) {
    let _ = CANCEL.set(cancel);
    let _ = RELEASE.set(release);
}

pub const AWIROH_REPLY_OK: u32 = 0;
pub const AWIROH_REPLY_ERR: u32 = 1;
pub const AWIROH_REPLY_DEFAULT: u32 = 2;
pub const AWIROH_REPLY_CANCELLED: u32 = 3;

pub enum Reply<T> {
    Ok(T),
    Err(String),
    Default,
    Cancelled,
}

struct ReplySlot(Box<dyn FnOnce(u32, *const c_void, *const awiroh_String) + Send>);

pub fn channel<T: Send + 'static>(
    conv: unsafe fn(*const c_void) -> T,
) -> (*mut c_void, oneshot::Receiver<Reply<T>>) {
    let (tx, rx) = oneshot::channel();
    let slot = ReplySlot(Box::new(move |status, value, err| {
        let r = match status {
            AWIROH_REPLY_OK => Reply::Ok(unsafe { conv(value) }),
            AWIROH_REPLY_ERR => Reply::Err(unsafe { (*err).as_str() }.to_owned()),
            AWIROH_REPLY_DEFAULT => Reply::Default,
            _ => Reply::Cancelled,
        };
        let _ = tx.send(r);
    }));
    (Box::into_raw(Box::new(slot)) as *mut c_void, rx)
}

pub unsafe fn no_value(_: *const c_void) {}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_reply(
    reply: *mut c_void,
    status: u32,
    value: *const c_void,
    err: *const awiroh_String,
) {
    crate::rt::sync(|| {
        let slot = unsafe { Box::from_raw(reply as *mut ReplySlot) };
        (slot.0)(status, value, err)
    })
}

pub fn now<T>(mut rx: oneshot::Receiver<Reply<T>>) -> Reply<T> {
    rx.try_recv().unwrap_or(Reply::Cancelled)
}

struct Guard {
    token: crate::rt::SendPtr<c_void>,
    done: bool,
}

impl Drop for Guard {
    fn drop(&mut self) {
        let t = self.token.get();
        if t.is_null() {
            return;
        }
        unsafe {
            if !self.done {
                if let Some(c) = CANCEL.get() {
                    c(t);
                }
            }
            if let Some(r) = RELEASE.get() {
                r(t);
            }
        }
    }
}

pub fn wait<T: Send>(
    token: *mut c_void,
    rx: oneshot::Receiver<Reply<T>>,
) -> impl std::future::Future<Output = Reply<T>> + Send {
    let guard = Guard {
        token: crate::rt::SendPtr(token),
        done: false,
    };
    async move {
        let mut guard = guard;
        let r = rx.await.unwrap_or(Reply::Cancelled);
        guard.done = true;
        r
    }
}

pub fn token(token: *mut c_void) -> crate::rt::SendPtr<c_void> {
    crate::rt::SendPtr(token)
}

#[derive(Debug)]
pub struct CallbackError(pub String);

impl std::fmt::Display for CallbackError {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        f.write_str(&self.0)
    }
}

impl std::error::Error for CallbackError {}

pub fn unanswered(what: &str) -> String {
    format!("{what} gave no answer")
}
