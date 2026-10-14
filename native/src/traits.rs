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

