#![allow(non_camel_case_types)]
#![allow(non_snake_case)]
#![allow(unused_unsafe)]
#![allow(unused_variables)]
#![allow(unused_parens)]
#![allow(unreachable_code)]
#![allow(deprecated)]
#![allow(clippy::all)]

use std::ffi::c_void;

use crate::callbacks::Reply;
use crate::conv::*;
use crate::ffi::*;
use crate::types::*;

#[repr(C)]
#[derive(Clone, Copy)]
pub struct iroh_protocol_ProtocolHandler_VTable {
    pub user: *mut c_void,
    pub drop: unsafe extern "C" fn(*mut c_void),
    pub on_accepting: unsafe extern "C" fn(*mut c_void, *mut awiroh_Box<iroh_endpoint_Accepting>, *mut c_void) -> *mut c_void,
    pub accept: unsafe extern "C" fn(*mut c_void, *mut awiroh_Box<iroh_endpoint_Connection>, *mut c_void) -> *mut c_void,
    pub shutdown: unsafe extern "C" fn(*mut c_void, *mut c_void) -> *mut c_void,
}

pub struct iroh_protocol_ProtocolHandler_Adapter(pub iroh_protocol_ProtocolHandler_VTable);

unsafe impl Send for iroh_protocol_ProtocolHandler_Adapter {}
unsafe impl Sync for iroh_protocol_ProtocolHandler_Adapter {}

impl std::fmt::Debug for iroh_protocol_ProtocolHandler_Adapter {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        f.write_str("ProtocolHandlerAdapter")
    }
}

impl Drop for iroh_protocol_ProtocolHandler_Adapter {
    fn drop(&mut self) {
        unsafe { (self.0.drop)(self.0.user) }
    }
}

impl iroh::protocol::ProtocolHandler for iroh_protocol_ProtocolHandler_Adapter {
    fn on_accepting(&self, accepting: iroh::endpoint::Accepting) -> impl std::future::Future<Output = Result<iroh::endpoint::Connection, iroh::protocol::AcceptError>> + Send {
        let (reply, rx) = crate::callbacks::channel(|p: *const c_void| unsafe { *Box::from_raw(p as *mut iroh_endpoint_Connection) });
        let mut __accepting = awiroh_Box::new(accepting);
        let token = unsafe { (self.0.on_accepting)(self.0.user, &mut __accepting, reply) };
        drop(__accepting);
        let r = crate::callbacks::wait(token, rx);
        async move {
            match r.await {
                Reply::Ok(v) => Ok(v),
                Reply::Err(m) => Err(iroh::protocol::AcceptError::from_err(crate::callbacks::CallbackError(m))),
                _ => Err(iroh::protocol::AcceptError::from_err(crate::callbacks::CallbackError(crate::callbacks::unanswered("ProtocolHandler::on_accepting")))),
            }
        }
    }

    fn accept(&self, connection: iroh::endpoint::Connection) -> impl std::future::Future<Output = Result<(), iroh::protocol::AcceptError>> + Send {
        let (reply, rx) = crate::callbacks::channel(crate::callbacks::no_value);
        let mut __connection = awiroh_Box::new(connection);
        let token = unsafe { (self.0.accept)(self.0.user, &mut __connection, reply) };
        drop(__connection);
        let r = crate::callbacks::wait(token, rx);
        async move {
            match r.await {
                Reply::Ok(v) => Ok(v),
                Reply::Err(m) => Err(iroh::protocol::AcceptError::from_err(crate::callbacks::CallbackError(m))),
                _ => Err(iroh::protocol::AcceptError::from_err(crate::callbacks::CallbackError(crate::callbacks::unanswered("ProtocolHandler::accept")))),
            }
        }
    }

    fn shutdown(&self) -> impl std::future::Future<Output = ()> + Send {
        let (reply, rx) = crate::callbacks::channel(crate::callbacks::no_value);
        let token = unsafe { (self.0.shutdown)(self.0.user, reply) };
        let r = crate::callbacks::wait(token, rx);
        async move {
            match r.await {
                Reply::Ok(v) => v,
                _ => <iroh_protocol_ProtocolHandler_Default as iroh::protocol::ProtocolHandler>::shutdown(&iroh_protocol_ProtocolHandler_Default, ).await,
            }
        }
    }
}

#[derive(Debug)]
pub struct iroh_protocol_ProtocolHandler_Default;

impl iroh::protocol::ProtocolHandler for iroh_protocol_ProtocolHandler_Default {
    fn accept(&self, _: iroh::endpoint::Connection) -> impl std::future::Future<Output = Result<(), iroh::protocol::AcceptError>> + Send {
        async { unreachable!() }
    }
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct iroh_endpoint_EndpointHooks_VTable {
    pub user: *mut c_void,
    pub drop: unsafe extern "C" fn(*mut c_void),
    pub before_connect: unsafe extern "C" fn(*mut c_void, *mut iroh_EndpointAddr, *mut awiroh_Vec<u8>, *mut c_void) -> *mut c_void,
    pub after_handshake: unsafe extern "C" fn(*mut c_void, *mut awiroh_Box<iroh_endpoint_Connection>, *mut c_void) -> *mut c_void,
}

pub struct iroh_endpoint_EndpointHooks_Adapter(pub iroh_endpoint_EndpointHooks_VTable);

unsafe impl Send for iroh_endpoint_EndpointHooks_Adapter {}
unsafe impl Sync for iroh_endpoint_EndpointHooks_Adapter {}

impl std::fmt::Debug for iroh_endpoint_EndpointHooks_Adapter {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        f.write_str("EndpointHooksAdapter")
    }
}

impl Drop for iroh_endpoint_EndpointHooks_Adapter {
    fn drop(&mut self) {
        unsafe { (self.0.drop)(self.0.user) }
    }
}

impl iroh::endpoint::EndpointHooks for iroh_endpoint_EndpointHooks_Adapter {
    fn before_connect<'a>(&'a self, _remote_addr: &'a iroh::EndpointAddr, _alpn: &'a [u8]) -> impl std::future::Future<Output = iroh::endpoint::BeforeConnectOutcome> + Send + 'a {
        let (reply, rx) = crate::callbacks::channel(|p: *const c_void| unsafe { iroh_endpoint_BeforeConnectOutcome_from(&*(p as *const iroh_endpoint_BeforeConnectOutcome)) });
        let mut __remote_addr = iroh_EndpointAddr_to(_remote_addr.clone());
        let mut __alpn = awiroh_Vec::new((_alpn.to_vec()).into_iter().map(|x| x).collect());
        let token = unsafe { (self.0.before_connect)(self.0.user, &mut __remote_addr, &mut __alpn, reply) };
        drop(__remote_addr);
        drop(__alpn);
        let r = crate::callbacks::wait(token, rx);
        async move {
            match r.await {
                Reply::Ok(v) => v,
                _ => <iroh_endpoint_EndpointHooks_Default as iroh::endpoint::EndpointHooks>::before_connect(&iroh_endpoint_EndpointHooks_Default, _remote_addr, _alpn).await,
            }
        }
    }

    fn after_handshake<'a>(&'a self, _conn: &'a iroh::endpoint::Connection) -> impl std::future::Future<Output = iroh::endpoint::AfterHandshakeOutcome> + Send + 'a {
        let (reply, rx) = crate::callbacks::channel(|p: *const c_void| unsafe { iroh_endpoint_AfterHandshakeOutcome_from(&*(p as *const iroh_endpoint_AfterHandshakeOutcome)) });
        let mut __conn = awiroh_Box::new(_conn.clone());
        let token = unsafe { (self.0.after_handshake)(self.0.user, &mut __conn, reply) };
        drop(__conn);
        let r = crate::callbacks::wait(token, rx);
        async move {
            match r.await {
                Reply::Ok(v) => v,
                _ => <iroh_endpoint_EndpointHooks_Default as iroh::endpoint::EndpointHooks>::after_handshake(&iroh_endpoint_EndpointHooks_Default, _conn).await,
            }
        }
    }
}

#[derive(Debug)]
pub struct iroh_endpoint_EndpointHooks_Default;

impl iroh::endpoint::EndpointHooks for iroh_endpoint_EndpointHooks_Default {
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct iroh_address_lookup_AddressLookup_VTable {
    pub user: *mut c_void,
    pub drop: unsafe extern "C" fn(*mut c_void),
    pub publish: unsafe extern "C" fn(*mut c_void, *mut awiroh_Box<iroh_endpoint_info_EndpointData>, *mut c_void) -> *mut c_void,
    pub resolve: unsafe extern "C" fn(*mut c_void, *mut iroh_PublicKey, *mut c_void) -> *mut c_void,
}

pub struct iroh_address_lookup_AddressLookup_Adapter(pub iroh_address_lookup_AddressLookup_VTable);

unsafe impl Send for iroh_address_lookup_AddressLookup_Adapter {}
unsafe impl Sync for iroh_address_lookup_AddressLookup_Adapter {}

impl std::fmt::Debug for iroh_address_lookup_AddressLookup_Adapter {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        f.write_str("AddressLookupAdapter")
    }
}

impl Drop for iroh_address_lookup_AddressLookup_Adapter {
    fn drop(&mut self) {
        unsafe { (self.0.drop)(self.0.user) }
    }
}

impl iroh::address_lookup::AddressLookup for iroh_address_lookup_AddressLookup_Adapter {
    fn publish(&self, _data: &iroh::endpoint_info::EndpointData) {
        let (reply, rx) = crate::callbacks::channel(crate::callbacks::no_value);
        let mut __data = awiroh_Box::new(_data.clone());
        let token = unsafe { (self.0.publish)(self.0.user, &mut __data, reply) };
        drop(__data);
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => <iroh_address_lookup_AddressLookup_Default as iroh::address_lookup::AddressLookup>::publish(&iroh_address_lookup_AddressLookup_Default, _data),
        }
    }

    fn resolve(&self, _endpoint_id: iroh::EndpointId) -> Option<n0_future::boxed::BoxStream<Result<iroh::address_lookup::Item, iroh::address_lookup::Error>>> {
        let (reply, rx) = crate::callbacks::channel(|p: *const c_void| unsafe { if p.is_null() { None } else { Some(Box::pin(awiroh_CStream_iroh_address_lookup_Item(*(p as *const awiroh_CStream_iroh_address_lookup_Item_VTable)).stream()) as n0_future::boxed::BoxStream<_>) } });
        let mut __endpoint_id = iroh_PublicKey_to(_endpoint_id);
        let token = unsafe { (self.0.resolve)(self.0.user, &mut __endpoint_id, reply) };
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => <iroh_address_lookup_AddressLookup_Default as iroh::address_lookup::AddressLookup>::resolve(&iroh_address_lookup_AddressLookup_Default, _endpoint_id),
        }
    }
}

#[derive(Debug)]
pub struct iroh_address_lookup_AddressLookup_Default;

impl iroh::address_lookup::AddressLookup for iroh_address_lookup_AddressLookup_Default {
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct iroh_address_lookup_AddressLookupBuilder_VTable {
    pub user: *mut c_void,
    pub drop: unsafe extern "C" fn(*mut c_void),
    pub into_address_lookup: unsafe extern "C" fn(*mut c_void, *mut awiroh_Box<iroh_endpoint_Endpoint>, *mut c_void) -> *mut c_void,
}

pub struct iroh_address_lookup_AddressLookupBuilder_Adapter(pub iroh_address_lookup_AddressLookupBuilder_VTable);

unsafe impl Send for iroh_address_lookup_AddressLookupBuilder_Adapter {}
unsafe impl Sync for iroh_address_lookup_AddressLookupBuilder_Adapter {}

impl std::fmt::Debug for iroh_address_lookup_AddressLookupBuilder_Adapter {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        f.write_str("AddressLookupBuilderAdapter")
    }
}

impl Drop for iroh_address_lookup_AddressLookupBuilder_Adapter {
    fn drop(&mut self) {
        unsafe { (self.0.drop)(self.0.user) }
    }
}

impl iroh::address_lookup::AddressLookupBuilder for iroh_address_lookup_AddressLookupBuilder_Adapter {
    fn into_address_lookup(self, endpoint: &iroh::endpoint::Endpoint) -> Result<impl iroh::address_lookup::AddressLookup, iroh::address_lookup::AddressLookupBuilderError> {
        let (reply, rx) = crate::callbacks::channel(|p: *const c_void| unsafe { iroh_address_lookup_AddressLookup_Adapter(*(p as *const iroh_address_lookup_AddressLookup_VTable)) });
        let mut __endpoint = awiroh_Box::new(endpoint.clone());
        let token = unsafe { (self.0.into_address_lookup)(self.0.user, &mut __endpoint, reply) };
        drop(__endpoint);
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => Ok(v),
            Reply::Err(m) => Err(iroh::address_lookup::AddressLookupBuilderError::from_err("awiroh", crate::callbacks::CallbackError(m))),
            _ => Err(iroh::address_lookup::AddressLookupBuilderError::from_err("awiroh", crate::callbacks::CallbackError(crate::callbacks::unanswered("AddressLookupBuilder::into_address_lookup")))),
        }
    }
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct iroh_endpoint_presets_Preset_VTable {
    pub user: *mut c_void,
    pub drop: unsafe extern "C" fn(*mut c_void),
    pub apply: unsafe extern "C" fn(*mut c_void, *mut awiroh_Box<iroh_endpoint_Builder>, *mut c_void) -> *mut c_void,
}

pub struct iroh_endpoint_presets_Preset_Adapter(pub iroh_endpoint_presets_Preset_VTable);

unsafe impl Send for iroh_endpoint_presets_Preset_Adapter {}
unsafe impl Sync for iroh_endpoint_presets_Preset_Adapter {}

impl std::fmt::Debug for iroh_endpoint_presets_Preset_Adapter {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        f.write_str("PresetAdapter")
    }
}

impl Drop for iroh_endpoint_presets_Preset_Adapter {
    fn drop(&mut self) {
        unsafe { (self.0.drop)(self.0.user) }
    }
}

impl iroh::endpoint::presets::Preset for iroh_endpoint_presets_Preset_Adapter {
    fn apply(self, builder: iroh::endpoint::Builder) -> iroh::endpoint::Builder {
        let (reply, rx) = crate::callbacks::channel(|p: *const c_void| unsafe { *Box::from_raw(p as *mut iroh_endpoint_Builder) });
        let mut __builder = awiroh_Box::new(builder);
        let token = unsafe { (self.0.apply)(self.0.user, &mut __builder, reply) };
        drop(__builder);
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => panic!("Preset::apply failed in C#, and has no default to fall back on"),
        }
    }
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct iroh_dns_Resolver_VTable {
    pub user: *mut c_void,
    pub drop: unsafe extern "C" fn(*mut c_void),
    pub lookup_ipv4: unsafe extern "C" fn(*mut c_void, *mut awiroh_String, *mut c_void) -> *mut c_void,
    pub lookup_ipv6: unsafe extern "C" fn(*mut c_void, *mut awiroh_String, *mut c_void) -> *mut c_void,
    pub lookup_txt: unsafe extern "C" fn(*mut c_void, *mut awiroh_String, *mut c_void) -> *mut c_void,
    pub clear_cache: unsafe extern "C" fn(*mut c_void, *mut c_void) -> *mut c_void,
    pub reset: unsafe extern "C" fn(*mut c_void, *mut c_void) -> *mut c_void,
}

pub struct iroh_dns_Resolver_Adapter(pub iroh_dns_Resolver_VTable);

unsafe impl Send for iroh_dns_Resolver_Adapter {}
unsafe impl Sync for iroh_dns_Resolver_Adapter {}

impl std::fmt::Debug for iroh_dns_Resolver_Adapter {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        f.write_str("ResolverAdapter")
    }
}

impl Drop for iroh_dns_Resolver_Adapter {
    fn drop(&mut self) {
        unsafe { (self.0.drop)(self.0.user) }
    }
}

impl iroh::dns::Resolver for iroh_dns_Resolver_Adapter {
    fn lookup_ipv4(&self, host: String) -> n0_future::boxed::BoxFuture<Result<iroh::dns::BoxIter<std::net::Ipv4Addr>, iroh::dns::DnsError>> {
        let (reply, rx) = crate::callbacks::channel(|p: *const c_void| unsafe { let v = unsafe { (&*(p as *const awiroh_Vec<std_net_IpAddr>)).as_slice() }.iter().map(|x| ipv4_addr_from_ffi(x)).collect::<Vec<_>>(); Box::new(v.into_iter()) as iroh::dns::BoxIter<_> });
        let mut __host = awiroh_String::new(String::from(host));
        let token = unsafe { (self.0.lookup_ipv4)(self.0.user, &mut __host, reply) };
        drop(__host);
        let r = crate::callbacks::wait(token, rx);
        Box::pin(async move {
            match r.await {
                Reply::Ok(v) => Ok(v),
                Reply::Err(m) => Err(iroh::dns::DnsError::from(n0_error::AnyError::from_std(crate::callbacks::CallbackError(m)))),
                _ => Err(iroh::dns::DnsError::from(n0_error::AnyError::from_std(crate::callbacks::CallbackError(crate::callbacks::unanswered("Resolver::lookup_ipv4"))))),
            }
        })
    }

    fn lookup_ipv6(&self, host: String) -> n0_future::boxed::BoxFuture<Result<iroh::dns::BoxIter<std::net::Ipv6Addr>, iroh::dns::DnsError>> {
        let (reply, rx) = crate::callbacks::channel(|p: *const c_void| unsafe { let v = unsafe { (&*(p as *const awiroh_Vec<std_net_IpAddr>)).as_slice() }.iter().map(|x| ipv6_addr_from_ffi(x)).collect::<Vec<_>>(); Box::new(v.into_iter()) as iroh::dns::BoxIter<_> });
        let mut __host = awiroh_String::new(String::from(host));
        let token = unsafe { (self.0.lookup_ipv6)(self.0.user, &mut __host, reply) };
        drop(__host);
        let r = crate::callbacks::wait(token, rx);
        Box::pin(async move {
            match r.await {
                Reply::Ok(v) => Ok(v),
                Reply::Err(m) => Err(iroh::dns::DnsError::from(n0_error::AnyError::from_std(crate::callbacks::CallbackError(m)))),
                _ => Err(iroh::dns::DnsError::from(n0_error::AnyError::from_std(crate::callbacks::CallbackError(crate::callbacks::unanswered("Resolver::lookup_ipv6"))))),
            }
        })
    }

    fn lookup_txt(&self, host: String) -> n0_future::boxed::BoxFuture<Result<iroh::dns::BoxIter<iroh::dns::TxtRecordData>, iroh::dns::DnsError>> {
        let (reply, rx) = crate::callbacks::channel(|p: *const c_void| unsafe { let v = unsafe { (&*(p as *const awiroh_Vec<awiroh_Box<iroh_dns_TxtRecordData>>)).as_slice() }.iter().map(|x| unsafe { (x).as_ref() }.clone()).collect::<Vec<_>>(); Box::new(v.into_iter()) as iroh::dns::BoxIter<_> });
        let mut __host = awiroh_String::new(String::from(host));
        let token = unsafe { (self.0.lookup_txt)(self.0.user, &mut __host, reply) };
        drop(__host);
        let r = crate::callbacks::wait(token, rx);
        Box::pin(async move {
            match r.await {
                Reply::Ok(v) => Ok(v),
                Reply::Err(m) => Err(iroh::dns::DnsError::from(n0_error::AnyError::from_std(crate::callbacks::CallbackError(m)))),
                _ => Err(iroh::dns::DnsError::from(n0_error::AnyError::from_std(crate::callbacks::CallbackError(crate::callbacks::unanswered("Resolver::lookup_txt"))))),
            }
        })
    }

    fn clear_cache(&self) {
        let (reply, rx) = crate::callbacks::channel(crate::callbacks::no_value);
        let token = unsafe { (self.0.clear_cache)(self.0.user, reply) };
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => (),
        }
    }

    fn reset(&self) -> Box<dyn iroh::dns::Resolver> {
        let (reply, rx) = crate::callbacks::channel(|p: *const c_void| unsafe { Box::new(iroh_dns_Resolver_Adapter(*(p as *const iroh_dns_Resolver_VTable))) as Box<dyn iroh::dns::Resolver> });
        let token = unsafe { (self.0.reset)(self.0.user, reply) };
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => panic!("Resolver::reset failed in C#, and has no default to fall back on"),
        }
    }
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct iroh_endpoint_Controller_VTable {
    pub user: *mut c_void,
    pub drop: unsafe extern "C" fn(*mut c_void),
    pub on_sent: unsafe extern "C" fn(*mut c_void, *mut std_time_Duration, *mut u64, *mut u64, *mut c_void) -> *mut c_void,
    pub on_packet_sent: unsafe extern "C" fn(*mut c_void, *mut std_time_Duration, *mut u16, *mut u64, *mut c_void) -> *mut c_void,
    pub on_cwnd_limited: unsafe extern "C" fn(*mut c_void, *mut c_void) -> *mut c_void,
    pub on_ack: unsafe extern "C" fn(*mut c_void, *mut std_time_Duration, *mut std_time_Duration, *mut u64, *mut u64, *mut bool, *mut awiroh_Box<iroh_endpoint_RttEstimator>, *mut c_void) -> *mut c_void,
    pub on_end_acks: unsafe extern "C" fn(*mut c_void, *mut std_time_Duration, *mut u64, *mut bool, *mut awiroh_Option<u64>, *mut c_void) -> *mut c_void,
    pub on_congestion_event: unsafe extern "C" fn(*mut c_void, *mut std_time_Duration, *mut std_time_Duration, *mut bool, *mut bool, *mut u64, *mut u64, *mut c_void) -> *mut c_void,
    pub on_packet_lost: unsafe extern "C" fn(*mut c_void, *mut u16, *mut u64, *mut std_time_Duration, *mut c_void) -> *mut c_void,
    pub on_spurious_congestion_event: unsafe extern "C" fn(*mut c_void, *mut c_void) -> *mut c_void,
    pub on_mtu_update: unsafe extern "C" fn(*mut c_void, *mut u16, *mut c_void) -> *mut c_void,
    pub on_ack_frequency_update: unsafe extern "C" fn(*mut c_void, *mut u64, *mut std_time_Duration, *mut c_void) -> *mut c_void,
    pub window: unsafe extern "C" fn(*mut c_void, *mut c_void) -> *mut c_void,
    pub metrics: unsafe extern "C" fn(*mut c_void, *mut c_void) -> *mut c_void,
    pub clone_box: unsafe extern "C" fn(*mut c_void, *mut c_void) -> *mut c_void,
    pub initial_window: unsafe extern "C" fn(*mut c_void, *mut c_void) -> *mut c_void,
}

pub struct iroh_endpoint_Controller_Adapter(pub iroh_endpoint_Controller_VTable);

unsafe impl Send for iroh_endpoint_Controller_Adapter {}
unsafe impl Sync for iroh_endpoint_Controller_Adapter {}

impl std::fmt::Debug for iroh_endpoint_Controller_Adapter {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        f.write_str("ControllerAdapter")
    }
}

impl Drop for iroh_endpoint_Controller_Adapter {
    fn drop(&mut self) {
        unsafe { (self.0.drop)(self.0.user) }
    }
}

impl iroh::endpoint::Controller for iroh_endpoint_Controller_Adapter {
    fn on_sent(&mut self, now: std::time::Instant, bytes: u64, largest_pn: u64) {
        let (reply, rx) = crate::callbacks::channel(crate::callbacks::no_value);
        let mut __now = instant_to_ffi(now);
        let mut __bytes = bytes;
        let mut __largest_pn = largest_pn;
        let token = unsafe { (self.0.on_sent)(self.0.user, &mut __now, &mut __bytes, &mut __largest_pn, reply) };
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => <iroh_endpoint_Controller_Default as iroh::endpoint::Controller>::on_sent(&mut iroh_endpoint_Controller_Default, now, bytes, largest_pn),
        }
    }

    fn on_packet_sent(&mut self, now: std::time::Instant, bytes: u16, pn: u64) {
        let (reply, rx) = crate::callbacks::channel(crate::callbacks::no_value);
        let mut __now = instant_to_ffi(now);
        let mut __bytes = bytes;
        let mut __pn = pn;
        let token = unsafe { (self.0.on_packet_sent)(self.0.user, &mut __now, &mut __bytes, &mut __pn, reply) };
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => <iroh_endpoint_Controller_Default as iroh::endpoint::Controller>::on_packet_sent(&mut iroh_endpoint_Controller_Default, now, bytes, pn),
        }
    }

    fn on_cwnd_limited(&mut self) {
        let (reply, rx) = crate::callbacks::channel(crate::callbacks::no_value);
        let token = unsafe { (self.0.on_cwnd_limited)(self.0.user, reply) };
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => <iroh_endpoint_Controller_Default as iroh::endpoint::Controller>::on_cwnd_limited(&mut iroh_endpoint_Controller_Default, ),
        }
    }

    fn on_ack(&mut self, now: std::time::Instant, sent: std::time::Instant, bytes: u64, pn: u64, app_limited: bool, rtt: &iroh::endpoint::RttEstimator) {
        let (reply, rx) = crate::callbacks::channel(crate::callbacks::no_value);
        let mut __now = instant_to_ffi(now);
        let mut __sent = instant_to_ffi(sent);
        let mut __bytes = bytes;
        let mut __pn = pn;
        let mut __app_limited = app_limited;
        let mut __rtt = awiroh_Box::new(rtt.clone());
        let token = unsafe { (self.0.on_ack)(self.0.user, &mut __now, &mut __sent, &mut __bytes, &mut __pn, &mut __app_limited, &mut __rtt, reply) };
        drop(__rtt);
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => <iroh_endpoint_Controller_Default as iroh::endpoint::Controller>::on_ack(&mut iroh_endpoint_Controller_Default, now, sent, bytes, pn, app_limited, rtt),
        }
    }

    fn on_end_acks(&mut self, now: std::time::Instant, in_flight: u64, app_limited: bool, largest_packet_num_acked: Option<u64>) {
        let (reply, rx) = crate::callbacks::channel(crate::callbacks::no_value);
        let mut __now = instant_to_ffi(now);
        let mut __in_flight = in_flight;
        let mut __app_limited = app_limited;
        let mut __largest_packet_num_acked = awiroh_Option::new((largest_packet_num_acked).map(|x| x));
        let token = unsafe { (self.0.on_end_acks)(self.0.user, &mut __now, &mut __in_flight, &mut __app_limited, &mut __largest_packet_num_acked, reply) };
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => <iroh_endpoint_Controller_Default as iroh::endpoint::Controller>::on_end_acks(&mut iroh_endpoint_Controller_Default, now, in_flight, app_limited, largest_packet_num_acked),
        }
    }

    fn on_congestion_event(&mut self, now: std::time::Instant, sent: std::time::Instant, is_persistent_congestion: bool, is_ecn: bool, lost_bytes: u64, largest_lost_pn: u64) {
        let (reply, rx) = crate::callbacks::channel(crate::callbacks::no_value);
        let mut __now = instant_to_ffi(now);
        let mut __sent = instant_to_ffi(sent);
        let mut __is_persistent_congestion = is_persistent_congestion;
        let mut __is_ecn = is_ecn;
        let mut __lost_bytes = lost_bytes;
        let mut __largest_lost_pn = largest_lost_pn;
        let token = unsafe { (self.0.on_congestion_event)(self.0.user, &mut __now, &mut __sent, &mut __is_persistent_congestion, &mut __is_ecn, &mut __lost_bytes, &mut __largest_lost_pn, reply) };
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => (),
        }
    }

    fn on_packet_lost(&mut self, lost_bytes: u16, pn: u64, now: std::time::Instant) {
        let (reply, rx) = crate::callbacks::channel(crate::callbacks::no_value);
        let mut __lost_bytes = lost_bytes;
        let mut __pn = pn;
        let mut __now = instant_to_ffi(now);
        let token = unsafe { (self.0.on_packet_lost)(self.0.user, &mut __lost_bytes, &mut __pn, &mut __now, reply) };
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => <iroh_endpoint_Controller_Default as iroh::endpoint::Controller>::on_packet_lost(&mut iroh_endpoint_Controller_Default, lost_bytes, pn, now),
        }
    }

    fn on_spurious_congestion_event(&mut self) {
        let (reply, rx) = crate::callbacks::channel(crate::callbacks::no_value);
        let token = unsafe { (self.0.on_spurious_congestion_event)(self.0.user, reply) };
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => <iroh_endpoint_Controller_Default as iroh::endpoint::Controller>::on_spurious_congestion_event(&mut iroh_endpoint_Controller_Default, ),
        }
    }

    fn on_mtu_update(&mut self, new_mtu: u16) {
        let (reply, rx) = crate::callbacks::channel(crate::callbacks::no_value);
        let mut __new_mtu = new_mtu;
        let token = unsafe { (self.0.on_mtu_update)(self.0.user, &mut __new_mtu, reply) };
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => (),
        }
    }

    fn on_ack_frequency_update(&mut self, ack_eliciting_threshold: u64, requested_max_ack_delay: std::time::Duration) {
        let (reply, rx) = crate::callbacks::channel(crate::callbacks::no_value);
        let mut __ack_eliciting_threshold = ack_eliciting_threshold;
        let mut __requested_max_ack_delay = duration_to_ffi(requested_max_ack_delay);
        let token = unsafe { (self.0.on_ack_frequency_update)(self.0.user, &mut __ack_eliciting_threshold, &mut __requested_max_ack_delay, reply) };
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => <iroh_endpoint_Controller_Default as iroh::endpoint::Controller>::on_ack_frequency_update(&mut iroh_endpoint_Controller_Default, ack_eliciting_threshold, requested_max_ack_delay),
        }
    }

    fn window(&self) -> u64 {
        let (reply, rx) = crate::callbacks::channel(|p: *const c_void| unsafe { *&*(p as *const u64) });
        let token = unsafe { (self.0.window)(self.0.user, reply) };
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => panic!("Controller::window failed in C#, and has no default to fall back on"),
        }
    }

    fn metrics(&self) -> iroh::endpoint::ControllerMetrics {
        let (reply, rx) = crate::callbacks::channel(|p: *const c_void| unsafe { iroh_endpoint_ControllerMetrics_from(&*(p as *const iroh_endpoint_ControllerMetrics)) });
        let token = unsafe { (self.0.metrics)(self.0.user, reply) };
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => panic!("Controller::metrics failed in C#, and has no default to fall back on"),
        }
    }

    fn clone_box(&self) -> Box<dyn iroh::endpoint::Controller> {
        let (reply, rx) = crate::callbacks::channel(|p: *const c_void| unsafe { Box::new(iroh_endpoint_Controller_Adapter(*(p as *const iroh_endpoint_Controller_VTable))) as Box<dyn iroh::endpoint::Controller> });
        let token = unsafe { (self.0.clone_box)(self.0.user, reply) };
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => panic!("Controller::clone_box failed in C#, and has no default to fall back on"),
        }
    }

    fn initial_window(&self) -> u64 {
        let (reply, rx) = crate::callbacks::channel(|p: *const c_void| unsafe { *&*(p as *const u64) });
        let token = unsafe { (self.0.initial_window)(self.0.user, reply) };
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => panic!("Controller::initial_window failed in C#, and has no default to fall back on"),
        }
    }

    fn into_any(self: Box<Self>) -> Box<dyn std::any::Any> {
        self
    }
}

#[derive(Debug)]
pub struct iroh_endpoint_Controller_Default;

impl iroh::endpoint::Controller for iroh_endpoint_Controller_Default {
    fn on_congestion_event(&mut self, _: std::time::Instant, _: std::time::Instant, _: bool, _: bool, _: u64, _: u64) {
        unreachable!()
    }
    fn on_mtu_update(&mut self, _: u16) {
        unreachable!()
    }
    fn window(&self) -> u64 {
        unreachable!()
    }
    fn metrics(&self) -> iroh::endpoint::ControllerMetrics {
        unreachable!()
    }
    fn clone_box(&self) -> Box<dyn iroh::endpoint::Controller> {
        unreachable!()
    }
    fn initial_window(&self) -> u64 {
        unreachable!()
    }
    fn into_any(self: Box<Self>) -> Box<dyn std::any::Any> {
        self
    }
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct iroh_endpoint_ControllerFactory_VTable {
    pub user: *mut c_void,
    pub drop: unsafe extern "C" fn(*mut c_void),
    pub build: unsafe extern "C" fn(*mut c_void, *mut std_time_Duration, *mut u16, *mut c_void) -> *mut c_void,
}

pub struct iroh_endpoint_ControllerFactory_Adapter(pub iroh_endpoint_ControllerFactory_VTable);

unsafe impl Send for iroh_endpoint_ControllerFactory_Adapter {}
unsafe impl Sync for iroh_endpoint_ControllerFactory_Adapter {}

impl std::fmt::Debug for iroh_endpoint_ControllerFactory_Adapter {
    fn fmt(&self, f: &mut std::fmt::Formatter<'_>) -> std::fmt::Result {
        f.write_str("ControllerFactoryAdapter")
    }
}

impl Drop for iroh_endpoint_ControllerFactory_Adapter {
    fn drop(&mut self) {
        unsafe { (self.0.drop)(self.0.user) }
    }
}

impl iroh::endpoint::ControllerFactory for iroh_endpoint_ControllerFactory_Adapter {
    fn build(self: std::sync::Arc<Self>, now: std::time::Instant, current_mtu: u16) -> Box<dyn iroh::endpoint::Controller> {
        let (reply, rx) = crate::callbacks::channel(|p: *const c_void| unsafe { Box::new(iroh_endpoint_Controller_Adapter(*(p as *const iroh_endpoint_Controller_VTable))) as Box<dyn iroh::endpoint::Controller> });
        let mut __now = instant_to_ffi(now);
        let mut __current_mtu = current_mtu;
        let token = unsafe { (self.0.build)(self.0.user, &mut __now, &mut __current_mtu, reply) };
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => panic!("ControllerFactory::build failed in C#, and has no default to fall back on"),
        }
    }
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct awiroh_Closure_iroh_endpoint_info_AddrFilter_new_f_VTable {
    pub user: *mut c_void,
    pub drop: unsafe extern "C" fn(*mut c_void),
    pub call: unsafe extern "C" fn(*mut c_void, *mut awiroh_Vec<iroh_TransportAddr>, *mut c_void) -> *mut c_void,
}

pub struct awiroh_Closure_iroh_endpoint_info_AddrFilter_new_f(pub awiroh_Closure_iroh_endpoint_info_AddrFilter_new_f_VTable);

unsafe impl Send for awiroh_Closure_iroh_endpoint_info_AddrFilter_new_f {}
unsafe impl Sync for awiroh_Closure_iroh_endpoint_info_AddrFilter_new_f {}

impl Drop for awiroh_Closure_iroh_endpoint_info_AddrFilter_new_f {
    fn drop(&mut self) {
        unsafe { (self.0.drop)(self.0.user) }
    }
}

impl awiroh_Closure_iroh_endpoint_info_AddrFilter_new_f {
    pub fn call<'a>(&self, a0: &'a Vec<iroh::TransportAddr>) -> std::borrow::Cow<'a, Vec<iroh::TransportAddr>> {
        let (reply, rx) = crate::callbacks::channel(|p: *const c_void| unsafe { unsafe { (&*(p as *const awiroh_Vec<iroh_TransportAddr>)).as_slice() }.iter().map(|x| iroh_TransportAddr_from(x)).collect::<Vec<_>>() });
        let mut __a0 = awiroh_Vec::new((a0.clone()).into_iter().map(|x| iroh_TransportAddr_to(x)).collect());
        let _ = unsafe { (self.0.call)(self.0.user, &mut __a0, reply) };
        drop(__a0);
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => std::borrow::Cow::Owned(v),
            _ => std::borrow::Cow::Borrowed(a0),
        }
    }
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct awiroh_Closure_iroh_protocol_RouterBuilder_incoming_filter_filter_VTable {
    pub user: *mut c_void,
    pub drop: unsafe extern "C" fn(*mut c_void),
    pub call: unsafe extern "C" fn(*mut c_void, *mut iroh_endpoint_Incoming, *mut c_void) -> *mut c_void,
}

pub struct awiroh_Closure_iroh_protocol_RouterBuilder_incoming_filter_filter(pub awiroh_Closure_iroh_protocol_RouterBuilder_incoming_filter_filter_VTable);

unsafe impl Send for awiroh_Closure_iroh_protocol_RouterBuilder_incoming_filter_filter {}
unsafe impl Sync for awiroh_Closure_iroh_protocol_RouterBuilder_incoming_filter_filter {}

impl Drop for awiroh_Closure_iroh_protocol_RouterBuilder_incoming_filter_filter {
    fn drop(&mut self) {
        unsafe { (self.0.drop)(self.0.user) }
    }
}

impl awiroh_Closure_iroh_protocol_RouterBuilder_incoming_filter_filter {
    pub fn call<'a>(&self, a0: &'a iroh::endpoint::Incoming) -> iroh::protocol::IncomingFilterOutcome {
        let (reply, rx) = crate::callbacks::channel(|p: *const c_void| unsafe { iroh_protocol_IncomingFilterOutcome_from(&*(p as *const iroh_protocol_IncomingFilterOutcome)) });
        let _ = unsafe { (self.0.call)(self.0.user, a0 as *const iroh_endpoint_Incoming as *mut iroh_endpoint_Incoming, reply) };
        match crate::callbacks::now(rx) {
            Reply::Ok(v) => v,
            _ => iroh::protocol::IncomingFilterOutcome::Accept,
        }
    }
}

pub struct awiroh_Watcher_iroh_EndpointAddr(pub Box<dyn crate::watcher::DynWatcher<iroh::EndpointAddr>>);

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_iroh_EndpointAddr_get(this: *mut awiroh_Watcher_iroh_EndpointAddr) -> iroh_EndpointAddr {
    crate::rt::sync(|| {
        let this = unsafe { &mut *this };
        let r = this.0.get();
        iroh_EndpointAddr_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_iroh_EndpointAddr_update(this: *mut awiroh_Watcher_iroh_EndpointAddr) -> bool {
    crate::rt::sync(|| unsafe { &mut *this }.0.update())
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_iroh_EndpointAddr_peek(this: *const awiroh_Watcher_iroh_EndpointAddr) -> iroh_EndpointAddr {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.0.peek();
        iroh_EndpointAddr_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_iroh_EndpointAddr_is_connected(this: *const awiroh_Watcher_iroh_EndpointAddr) -> bool {
    crate::rt::sync(|| unsafe { &*this }.0.is_connected())
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_iroh_EndpointAddr_clone(this: *const awiroh_Watcher_iroh_EndpointAddr) -> *mut awiroh_Watcher_iroh_EndpointAddr {
    crate::rt::sync(|| Box::into_raw(Box::new(awiroh_Watcher_iroh_EndpointAddr(unsafe { &*this }.0.clone_box()))))
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_iroh_EndpointAddr_updated(this: *mut awiroh_Watcher_iroh_EndpointAddr, cb: crate::rt::Callback, user: *mut c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = this.0.updated().await;
            awiroh_Result::new(r.map(|v| iroh_EndpointAddr_to(v)).map_err(|e| awiroh_String::new(e.to_string())))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_iroh_EndpointAddr_stream(this: *mut awiroh_Watcher_iroh_EndpointAddr) -> awiroh_Box<crate::traits::awiroh_RStream_iroh_EndpointAddr> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.0.stream();
        awiroh_Box::new(crate::traits::awiroh_RStream_iroh_EndpointAddr(Box::pin(r)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_iroh_EndpointAddr_stream_updates_only(this: *mut awiroh_Watcher_iroh_EndpointAddr) -> awiroh_Box<crate::traits::awiroh_RStream_iroh_EndpointAddr> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.0.stream_updates_only();
        awiroh_Box::new(crate::traits::awiroh_RStream_iroh_EndpointAddr(Box::pin(r)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_iroh_EndpointAddr_free(p: *mut awiroh_Watcher_iroh_EndpointAddr) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

pub struct awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(pub Box<dyn crate::watcher::DynWatcher<Vec<iroh::endpoint::RelayStatus>>>);

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_get(this: *mut awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr) -> awiroh_Vec<awiroh_Box<iroh_endpoint_RelayStatus>> {
    crate::rt::sync(|| {
        let this = unsafe { &mut *this };
        let r = this.0.get();
        awiroh_Vec::new((r).into_iter().map(|x| awiroh_Box::new(x)).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_update(this: *mut awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr) -> bool {
    crate::rt::sync(|| unsafe { &mut *this }.0.update())
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_peek(this: *const awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr) -> awiroh_Vec<awiroh_Box<iroh_endpoint_RelayStatus>> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.0.peek();
        awiroh_Vec::new((r).into_iter().map(|x| awiroh_Box::new(x)).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_is_connected(this: *const awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr) -> bool {
    crate::rt::sync(|| unsafe { &*this }.0.is_connected())
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_clone(this: *const awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr) -> *mut awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr {
    crate::rt::sync(|| Box::into_raw(Box::new(awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(unsafe { &*this }.0.clone_box()))))
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_updated(this: *mut awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr, cb: crate::rt::Callback, user: *mut c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = this.0.updated().await;
            awiroh_Result::new(r.map(|v| awiroh_Vec::new((v).into_iter().map(|x| awiroh_Box::new(x)).collect())).map_err(|e| awiroh_String::new(e.to_string())))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_stream(this: *mut awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr) -> awiroh_Box<crate::traits::awiroh_RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.0.stream();
        awiroh_Box::new(crate::traits::awiroh_RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(Box::pin(r)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_stream_updates_only(this: *mut awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr) -> awiroh_Box<crate::traits::awiroh_RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.0.stream_updates_only();
        awiroh_Box::new(crate::traits::awiroh_RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(Box::pin(r)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_free(p: *mut awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

pub struct awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport(pub Box<dyn crate::watcher::DynWatcher<Option<iroh::unstable_net_report::NetReport>>>);

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport_get(this: *mut awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport) -> awiroh_Option<iroh_unstable_net_report_NetReport> {
    crate::rt::sync(|| {
        let this = unsafe { &mut *this };
        let r = this.0.get();
        awiroh_Option::new((r).map(|x| iroh_unstable_net_report_NetReport_to(x)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport_update(this: *mut awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport) -> bool {
    crate::rt::sync(|| unsafe { &mut *this }.0.update())
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport_peek(this: *const awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport) -> awiroh_Option<iroh_unstable_net_report_NetReport> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.0.peek();
        awiroh_Option::new((r).map(|x| iroh_unstable_net_report_NetReport_to(x)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport_is_connected(this: *const awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport) -> bool {
    crate::rt::sync(|| unsafe { &*this }.0.is_connected())
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport_clone(this: *const awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport) -> *mut awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport {
    crate::rt::sync(|| Box::into_raw(Box::new(awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport(unsafe { &*this }.0.clone_box()))))
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport_updated(this: *mut awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport, cb: crate::rt::Callback, user: *mut c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = this.0.updated().await;
            awiroh_Result::new(r.map(|v| awiroh_Option::new((v).map(|x| iroh_unstable_net_report_NetReport_to(x)))).map_err(|e| awiroh_String::new(e.to_string())))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport_stream(this: *mut awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport) -> awiroh_Box<crate::traits::awiroh_RStream_awiroh_Option_iroh_unstable_net_report_NetReport> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.0.stream();
        awiroh_Box::new(crate::traits::awiroh_RStream_awiroh_Option_iroh_unstable_net_report_NetReport(Box::pin(r)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport_stream_updates_only(this: *mut awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport) -> awiroh_Box<crate::traits::awiroh_RStream_awiroh_Option_iroh_unstable_net_report_NetReport> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.0.stream_updates_only();
        awiroh_Box::new(crate::traits::awiroh_RStream_awiroh_Option_iroh_unstable_net_report_NetReport(Box::pin(r)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport_initialized(this: *mut awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport, cb: crate::rt::Callback, user: *mut c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = crate::watcher::initialized(&mut *this.0).await;
            iroh_unstable_net_report_NetReport_to(r)
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport_free(p: *mut awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[repr(C)]
#[derive(Clone, Copy)]
pub struct awiroh_CStream_iroh_address_lookup_Item_VTable {
    pub user: *mut c_void,
    pub drop: unsafe extern "C" fn(*mut c_void),
    pub next: unsafe extern "C" fn(*mut c_void, *mut c_void) -> *mut c_void,
}

pub struct awiroh_CStream_iroh_address_lookup_Item(awiroh_CStream_iroh_address_lookup_Item_VTable);

unsafe impl Send for awiroh_CStream_iroh_address_lookup_Item {}
unsafe impl Sync for awiroh_CStream_iroh_address_lookup_Item {}

impl Drop for awiroh_CStream_iroh_address_lookup_Item {
    fn drop(&mut self) {
        unsafe { (self.0.drop)(self.0.user) }
    }
}

impl awiroh_CStream_iroh_address_lookup_Item {
    pub fn stream(self) -> impl n0_future::Stream<Item = Result<iroh::address_lookup::Item, iroh::address_lookup::Error>> + Send + 'static {
        futures_util::stream::unfold(self, |s| async move {
            let (reply, rx) = crate::callbacks::channel(|p: *const c_void| unsafe {
                if p.is_null() { None } else { Some(*Box::from_raw(p as *mut iroh_address_lookup_Item)) }
            });
            let token = crate::callbacks::token(unsafe { (s.0.next)(s.0.user, reply) });
            match crate::callbacks::wait(token.get(), rx).await {
                Reply::Ok(Some(v)) => Some((Ok(v), s)),
                Reply::Err(m) => Some((Err(iroh::address_lookup::Error::from_err("awiroh", crate::callbacks::CallbackError(m))), s)),
                _ => None,
            }
        })
    }
}

pub struct awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr(pub std::pin::Pin<Box<dyn n0_future::Stream<Item = Result<iroh::address_lookup::Item, iroh::address_lookup::Error>> + Send>>);

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_next(this: *mut awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr, cb: crate::rt::Callback, user: *mut c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = futures_util::StreamExt::next(&mut this.0).await;
            awiroh_Option::new(r.map(|x| awiroh_Result::new(x.map(|v| awiroh_Box::new(v)).map_err(|e| awiroh_Box::new(e)))))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_free(p: *mut awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

pub struct awiroh_RStream_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed(pub std::pin::Pin<Box<dyn n0_future::Stream<Item = Result<Result<iroh::address_lookup::Item, iroh::address_lookup::Error>, iroh::address_lookup::AddressLookupFailed>> + Send>>);

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_RStream_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed_next(this: *mut awiroh_RStream_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed, cb: crate::rt::Callback, user: *mut c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = futures_util::StreamExt::next(&mut this.0).await;
            awiroh_Option::new(r.map(|x| awiroh_Result::new(x.map(|v| awiroh_Result::new(v.map(|v| awiroh_Box::new(v)).map_err(|e| awiroh_Box::new(e)))).map_err(|e| iroh_address_lookup_AddressLookupFailed_to(e)))))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_RStream_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed_free(p: *mut awiroh_RStream_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

pub struct awiroh_RStream_iroh_EndpointAddr(pub std::pin::Pin<Box<dyn n0_future::Stream<Item = iroh::EndpointAddr> + Send>>);

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_RStream_iroh_EndpointAddr_next(this: *mut awiroh_RStream_iroh_EndpointAddr, cb: crate::rt::Callback, user: *mut c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = futures_util::StreamExt::next(&mut this.0).await;
            awiroh_Option::new(r.map(|x| iroh_EndpointAddr_to(x)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_RStream_iroh_EndpointAddr_free(p: *mut awiroh_RStream_iroh_EndpointAddr) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

pub struct awiroh_RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(pub std::pin::Pin<Box<dyn n0_future::Stream<Item = Vec<iroh::endpoint::RelayStatus>> + Send>>);

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_next(this: *mut awiroh_RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr, cb: crate::rt::Callback, user: *mut c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = futures_util::StreamExt::next(&mut this.0).await;
            awiroh_Option::new(r.map(|x| awiroh_Vec::new((x).into_iter().map(|x| awiroh_Box::new(x)).collect())))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr_free(p: *mut awiroh_RStream_awiroh_Vec_iroh_endpoint_RelayStatus_ptr) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

pub struct awiroh_RStream_awiroh_Option_iroh_unstable_net_report_NetReport(pub std::pin::Pin<Box<dyn n0_future::Stream<Item = Option<iroh::unstable_net_report::NetReport>> + Send>>);

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_RStream_awiroh_Option_iroh_unstable_net_report_NetReport_next(this: *mut awiroh_RStream_awiroh_Option_iroh_unstable_net_report_NetReport, cb: crate::rt::Callback, user: *mut c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = futures_util::StreamExt::next(&mut this.0).await;
            awiroh_Option::new(r.map(|x| awiroh_Option::new((x).map(|x| iroh_unstable_net_report_NetReport_to(x)))))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_RStream_awiroh_Option_iroh_unstable_net_report_NetReport_free(p: *mut awiroh_RStream_awiroh_Option_iroh_unstable_net_report_NetReport) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

pub struct awiroh_RStream_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError(pub std::pin::Pin<Box<dyn n0_future::Stream<Item = Result<std::net::IpAddr, iroh::dns::DnsError>> + Send>>);

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_RStream_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError_next(this: *mut awiroh_RStream_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError, cb: crate::rt::Callback, user: *mut c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = futures_util::StreamExt::next(&mut this.0).await;
            awiroh_Option::new(r.map(|x| awiroh_Result::new(x.map(|v| ip_addr_to_ffi(v)).map_err(|e| iroh_dns_DnsError_to(e)))))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_RStream_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError_free(p: *mut awiroh_RStream_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}
