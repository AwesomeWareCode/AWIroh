#![allow(non_camel_case_types)]
#![allow(dead_code)]

use std::mem::MaybeUninit;

#[repr(C)]
pub struct awiroh_String {
    pub ptr: *mut u8,
    pub len: usize,
    pub cap: usize,
}

impl awiroh_String {
    pub fn new(s: String) -> Self {
        let mut s = std::mem::ManuallyDrop::new(s.into_bytes());
        Self {
            ptr: s.as_mut_ptr(),
            len: s.len(),
            cap: s.capacity(),
        }
    }

    pub unsafe fn as_str<'a>(&self) -> &'a str {
        if self.len == 0 {
            return "";
        }
        unsafe { std::str::from_utf8_unchecked(std::slice::from_raw_parts(self.ptr, self.len)) }
    }
}

impl Drop for awiroh_String {
    fn drop(&mut self) {
        if !self.ptr.is_null() && self.cap != 0 {
            unsafe { drop(Vec::from_raw_parts(self.ptr, self.len, self.cap)) };
        }
    }
}

#[repr(C)]
pub struct awiroh_Vec<T> {
    pub ptr: *mut T,
    pub len: usize,
    pub cap: usize,
}

impl<T> awiroh_Vec<T> {
    pub fn new(v: Vec<T>) -> Self {
        let mut v = std::mem::ManuallyDrop::new(v);
        Self {
            ptr: v.as_mut_ptr(),
            len: v.len(),
            cap: v.capacity(),
        }
    }

    pub unsafe fn as_slice<'a>(&self) -> &'a [T] {
        if self.len == 0 {
            return &[];
        }
        unsafe { std::slice::from_raw_parts(self.ptr, self.len) }
    }
}

impl<T> Drop for awiroh_Vec<T> {
    fn drop(&mut self) {
        if !self.ptr.is_null() && self.cap != 0 {
            unsafe { drop(Vec::from_raw_parts(self.ptr, self.len, self.cap)) };
        }
    }
}

#[repr(transparent)]
pub struct awiroh_Box<T>(pub *mut T);

impl<T> awiroh_Box<T> {
    pub fn new(v: T) -> Self {
        Self(Box::into_raw(Box::new(v)))
    }

    pub fn null() -> Self {
        Self(std::ptr::null_mut())
    }

    pub fn is_null(&self) -> bool {
        self.0.is_null()
    }

    pub unsafe fn as_ref<'a>(&self) -> &'a T {
        unsafe { &*self.0 }
    }
}

impl<T> Drop for awiroh_Box<T> {
    fn drop(&mut self) {
        if !self.0.is_null() {
            unsafe { drop(Box::from_raw(self.0)) };
        }
    }
}

#[repr(C)]
pub struct awiroh_Option<T> {
    pub is_some: bool,
    pub value: MaybeUninit<T>,
}

impl<T> awiroh_Option<T> {
    pub fn new(v: Option<T>) -> Self {
        match v {
            Some(v) => Self {
                is_some: true,
                value: MaybeUninit::new(v),
            },
            None => Self {
                is_some: false,
                value: MaybeUninit::uninit(),
            },
        }
    }

    pub unsafe fn as_option<'a>(&self) -> Option<&'a T> {
        if self.is_some {
            Some(unsafe { &*self.value.as_ptr() })
        } else {
            None
        }
    }
}

impl<T> Drop for awiroh_Option<T> {
    fn drop(&mut self) {
        if self.is_some {
            unsafe { self.value.assume_init_drop() };
        }
    }
}

#[repr(C)]
pub struct awiroh_Tuple2<A, B> {
    pub _0: A,
    pub _1: B,
}

#[repr(C, u32)]
pub enum awiroh_Result<T, E> {
    Ok(T),
    Err(E),
}

impl<T, E> awiroh_Result<T, E> {
    pub fn new(r: Result<T, E>) -> Self {
        match r {
            Ok(v) => Self::Ok(v),
            Err(e) => Self::Err(e),
        }
    }
}

#[repr(C)]
#[derive(Clone, Copy, Default)]
pub struct awiroh_Unit {
    pub _0: u8,
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct std_net_SocketAddrV4 {
    pub ip: [u8; 4],
    pub port: u16,
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct std_net_SocketAddrV6 {
    pub ip: [u8; 16],
    pub port: u16,
    pub flowinfo: u32,
    pub scope_id: u32,
}

#[repr(C, u32)]
#[derive(Clone, Copy)]
pub enum std_net_SocketAddr {
    V4(std_net_SocketAddrV4),
    V6(std_net_SocketAddrV6),
}

#[repr(C, u32)]
#[derive(Clone, Copy)]
pub enum std_net_IpAddr {
    V4([u8; 4]),
    V6([u8; 16]),
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct std_time_Duration {
    pub secs: u64,
    pub nanos: u32,
}

pub fn socket_addr_v4_to_ffi(a: std::net::SocketAddrV4) -> std_net_SocketAddrV4 {
    std_net_SocketAddrV4 {
        ip: a.ip().octets(),
        port: a.port(),
    }
}

pub fn socket_addr_v4_from_ffi(a: &std_net_SocketAddrV4) -> std::net::SocketAddrV4 {
    std::net::SocketAddrV4::new(a.ip.into(), a.port)
}

pub fn socket_addr_v6_to_ffi(a: std::net::SocketAddrV6) -> std_net_SocketAddrV6 {
    std_net_SocketAddrV6 {
        ip: a.ip().octets(),
        port: a.port(),
        flowinfo: a.flowinfo(),
        scope_id: a.scope_id(),
    }
}

pub fn socket_addr_v6_from_ffi(a: &std_net_SocketAddrV6) -> std::net::SocketAddrV6 {
    std::net::SocketAddrV6::new(a.ip.into(), a.port, a.flowinfo, a.scope_id)
}

pub fn socket_addr_to_ffi(a: std::net::SocketAddr) -> std_net_SocketAddr {
    match a {
        std::net::SocketAddr::V4(a) => std_net_SocketAddr::V4(socket_addr_v4_to_ffi(a)),
        std::net::SocketAddr::V6(a) => std_net_SocketAddr::V6(socket_addr_v6_to_ffi(a)),
    }
}

pub fn socket_addr_from_ffi(a: &std_net_SocketAddr) -> std::net::SocketAddr {
    match a {
        std_net_SocketAddr::V4(a) => std::net::SocketAddr::V4(socket_addr_v4_from_ffi(a)),
        std_net_SocketAddr::V6(a) => std::net::SocketAddr::V6(socket_addr_v6_from_ffi(a)),
    }
}

pub fn ip_addr_to_ffi(a: std::net::IpAddr) -> std_net_IpAddr {
    match a {
        std::net::IpAddr::V4(a) => std_net_IpAddr::V4(a.octets()),
        std::net::IpAddr::V6(a) => std_net_IpAddr::V6(a.octets()),
    }
}

pub fn ip_addr_from_ffi(a: &std_net_IpAddr) -> std::net::IpAddr {
    match a {
        std_net_IpAddr::V4(a) => std::net::IpAddr::V4((*a).into()),
        std_net_IpAddr::V6(a) => std::net::IpAddr::V6((*a).into()),
    }
}

pub fn duration_to_ffi(d: std::time::Duration) -> std_time_Duration {
    std_time_Duration {
        secs: d.as_secs(),
        nanos: d.subsec_nanos(),
    }
}

pub fn duration_from_ffi(d: &std_time_Duration) -> std::time::Duration {
    std::time::Duration::new(d.secs, d.nanos)
}

static EPOCH: std::sync::OnceLock<std::time::Instant> = std::sync::OnceLock::new();

pub fn epoch() -> std::time::Instant {
    *EPOCH.get_or_init(std::time::Instant::now)
}

pub fn instant_to_ffi(i: std::time::Instant) -> std_time_Duration {
    duration_to_ffi(i.saturating_duration_since(epoch()))
}

pub fn instant_from_ffi(d: &std_time_Duration) -> std::time::Instant {
    epoch() + duration_from_ffi(d)
}

pub unsafe fn slice_from_raw<'a, T>(ptr: *const T, len: usize) -> &'a [T] {
    if len == 0 {
        return &[];
    }
    unsafe { std::slice::from_raw_parts(ptr, len) }
}

pub unsafe fn slice_from_raw_mut<'a, T>(ptr: *mut T, len: usize) -> &'a mut [T] {
    if len == 0 {
        return &mut [];
    }
    unsafe { std::slice::from_raw_parts_mut(ptr, len) }
}

#[repr(C)]
pub struct awiroh_Tuple3<A, B, C> {
    pub _0: A,
    pub _1: B,
    pub _2: C,
}

pub fn ipv4_addr_from_ffi(a: &std_net_IpAddr) -> std::net::Ipv4Addr {
    match ip_addr_from_ffi(a) {
        std::net::IpAddr::V4(v) => v,
        std::net::IpAddr::V6(v) => v.to_ipv4_mapped().expect("expected an IPv4 address"),
    }
}

pub fn ipv6_addr_from_ffi(a: &std_net_IpAddr) -> std::net::Ipv6Addr {
    match ip_addr_from_ffi(a) {
        std::net::IpAddr::V4(v) => v.to_ipv6_mapped(),
        std::net::IpAddr::V6(v) => v,
    }
}
