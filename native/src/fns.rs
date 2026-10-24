#![allow(non_snake_case)]
#![allow(unused_unsafe)]
#![allow(unused_variables)]
#![allow(unused_parens)]
#![allow(unreachable_code)]
#![allow(deprecated)]
#![allow(noop_method_call)]
#![allow(clippy::all)]

use crate::conv::*;
use crate::ffi::*;
use crate::types::*;

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_tls_CaTlsConfig_embedded() -> awiroh_Box<iroh_tls_CaTlsConfig> {
    crate::rt::sync(|| {
        let r = iroh::tls::CaTlsConfig::embedded();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_tls_CaTlsConfig_clone(this: *const iroh_tls_CaTlsConfig) -> awiroh_Box<iroh_tls_CaTlsConfig> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_tls_CaTlsConfig_default() -> awiroh_Box<iroh_tls_CaTlsConfig> {
    crate::rt::sync(|| {
        let r = <iroh::tls::CaTlsConfig as Default>::default();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_dns_DnsAddressLookup_builder(a_origin_domain: *const awiroh_String) -> awiroh_Box<iroh_address_lookup_dns_DnsAddressLookupBuilder> {
    crate::rt::sync(|| {
        let a_origin_domain = unsafe { (unsafe { &*a_origin_domain }).as_str() }.to_owned();
        let r = iroh::address_lookup::dns::DnsAddressLookup::builder(a_origin_domain);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_dns_DnsAddressLookup_n0_dns() -> awiroh_Box<iroh_address_lookup_dns_DnsAddressLookupBuilder> {
    crate::rt::sync(|| {
        let r = iroh::address_lookup::dns::DnsAddressLookup::n0_dns();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_dns_DnsAddressLookup_AddressLookup_publish(this: *const iroh_address_lookup_dns_DnsAddressLookup, a__data: *const iroh_endpoint_info_EndpointData) {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let a__data = unsafe { &*a__data };
        <iroh::address_lookup::dns::DnsAddressLookup as iroh::address_lookup::AddressLookup>::publish(this, a__data);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_dns_DnsAddressLookup_AddressLookup_resolve(this: *const iroh_address_lookup_dns_DnsAddressLookup, a__endpoint_id: iroh_PublicKey) -> awiroh_Box<crate::traits::awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr> {
    crate::rt::sync(|| {
        let a__endpoint_id = iroh_PublicKey_from(&a__endpoint_id);
        let this = unsafe { &*this };
        let r = <iroh::address_lookup::dns::DnsAddressLookup as iroh::address_lookup::AddressLookup>::resolve(this, a__endpoint_id);
        match r { Some(x) => awiroh_Box::new(crate::traits::awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr(Box::pin(x))), None => awiroh_Box::null() }
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_dns_DnsAddressLookupBuilder_dns_resolver(this: *mut iroh_address_lookup_dns_DnsAddressLookupBuilder, a_dns_resolver: *mut iroh_dns_DnsResolver) -> awiroh_Box<iroh_address_lookup_dns_DnsAddressLookupBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_dns_resolver = unsafe { *Box::from_raw(a_dns_resolver) };
        let r = this.dns_resolver(a_dns_resolver);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_dns_DnsAddressLookupBuilder_build(this: *mut iroh_address_lookup_dns_DnsAddressLookupBuilder) -> awiroh_Box<iroh_address_lookup_dns_DnsAddressLookup> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.build();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_memory_MemoryLookup_new() -> awiroh_Box<iroh_address_lookup_memory_MemoryLookup> {
    crate::rt::sync(|| {
        let r = iroh::address_lookup::memory::MemoryLookup::new();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_memory_MemoryLookup_with_provenance(a_provenance: *const awiroh_String) -> awiroh_Box<iroh_address_lookup_memory_MemoryLookup> {
    crate::rt::sync(|| {
        let a_provenance = unsafe { (unsafe { &*a_provenance }).as_str() }.to_owned();
        let r = iroh::address_lookup::memory::MemoryLookup::with_provenance(Box::leak(a_provenance.into_boxed_str()));
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_memory_MemoryLookup_from_endpoint_info(a_infos: *const awiroh_Vec<iroh_endpoint_info_EndpointInfo>) -> awiroh_Box<iroh_address_lookup_memory_MemoryLookup> {
    crate::rt::sync(|| {
        let a_infos = unsafe { (unsafe { &*a_infos }).as_slice() }.iter().map(|x| iroh_endpoint_info_EndpointInfo_from(x)).collect::<Vec<_>>();
        let r = iroh::address_lookup::memory::MemoryLookup::from_endpoint_info(a_infos);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_memory_MemoryLookup_set_endpoint_info(this: *const iroh_address_lookup_memory_MemoryLookup, a_endpoint_info: *const iroh_endpoint_info_EndpointInfo) -> awiroh_Box<iroh_endpoint_info_EndpointData> {
    crate::rt::sync(|| {
        let a_endpoint_info = iroh_endpoint_info_EndpointInfo_from(unsafe { &*a_endpoint_info });
        let this = unsafe { &*this };
        let r = this.set_endpoint_info(a_endpoint_info);
        match r { Some(x) => awiroh_Box::new(x), None => awiroh_Box::null() }
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_memory_MemoryLookup_add_endpoint_info(this: *const iroh_address_lookup_memory_MemoryLookup, a_endpoint_info: *const iroh_endpoint_info_EndpointInfo) {
    crate::rt::sync(|| {
        let a_endpoint_info = iroh_endpoint_info_EndpointInfo_from(unsafe { &*a_endpoint_info });
        let this = unsafe { &*this };
        this.add_endpoint_info(a_endpoint_info);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_memory_MemoryLookup_get_endpoint_info(this: *const iroh_address_lookup_memory_MemoryLookup, a_endpoint_id: iroh_PublicKey) -> awiroh_Option<iroh_endpoint_info_EndpointInfo> {
    crate::rt::sync(|| {
        let a_endpoint_id = iroh_PublicKey_from(&a_endpoint_id);
        let this = unsafe { &*this };
        let r = this.get_endpoint_info(a_endpoint_id);
        awiroh_Option::new((r).map(|x| iroh_endpoint_info_EndpointInfo_to(x)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_memory_MemoryLookup_remove_endpoint_info(this: *const iroh_address_lookup_memory_MemoryLookup, a_endpoint_id: iroh_PublicKey) -> awiroh_Option<iroh_endpoint_info_EndpointInfo> {
    crate::rt::sync(|| {
        let a_endpoint_id = iroh_PublicKey_from(&a_endpoint_id);
        let this = unsafe { &*this };
        let r = this.remove_endpoint_info(a_endpoint_id);
        awiroh_Option::new((r).map(|x| iroh_endpoint_info_EndpointInfo_to(x)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_memory_MemoryLookup_clone(this: *const iroh_address_lookup_memory_MemoryLookup) -> awiroh_Box<iroh_address_lookup_memory_MemoryLookup> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_memory_MemoryLookup_default() -> awiroh_Box<iroh_address_lookup_memory_MemoryLookup> {
    crate::rt::sync(|| {
        let r = <iroh::address_lookup::memory::MemoryLookup as Default>::default();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_memory_MemoryLookup_AddressLookup_publish(this: *const iroh_address_lookup_memory_MemoryLookup, a__data: *const iroh_endpoint_info_EndpointData) {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let a__data = unsafe { &*a__data };
        <iroh::address_lookup::memory::MemoryLookup as iroh::address_lookup::AddressLookup>::publish(this, a__data);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_memory_MemoryLookup_AddressLookup_resolve(this: *const iroh_address_lookup_memory_MemoryLookup, a__endpoint_id: iroh_PublicKey) -> awiroh_Box<crate::traits::awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr> {
    crate::rt::sync(|| {
        let a__endpoint_id = iroh_PublicKey_from(&a__endpoint_id);
        let this = unsafe { &*this };
        let r = <iroh::address_lookup::memory::MemoryLookup as iroh::address_lookup::AddressLookup>::resolve(this, a__endpoint_id);
        match r { Some(x) => awiroh_Box::new(crate::traits::awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr(Box::pin(x))), None => awiroh_Box::null() }
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrPublisherBuilder_ttl(this: *mut iroh_address_lookup_pkarr_PkarrPublisherBuilder, a_ttl: u32) -> awiroh_Box<iroh_address_lookup_pkarr_PkarrPublisherBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_ttl = *&a_ttl;
        let r = this.ttl(a_ttl);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrPublisherBuilder_republish_interval(this: *mut iroh_address_lookup_pkarr_PkarrPublisherBuilder, a_republish_interval: std_time_Duration) -> awiroh_Box<iroh_address_lookup_pkarr_PkarrPublisherBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_republish_interval = duration_from_ffi(&a_republish_interval);
        let r = this.republish_interval(a_republish_interval);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrPublisherBuilder_dns_resolver(this: *mut iroh_address_lookup_pkarr_PkarrPublisherBuilder, a_dns_resolver: *mut iroh_dns_DnsResolver) -> awiroh_Box<iroh_address_lookup_pkarr_PkarrPublisherBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_dns_resolver = unsafe { *Box::from_raw(a_dns_resolver) };
        let r = this.dns_resolver(a_dns_resolver);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrPublisherBuilder_addr_filter(this: *mut iroh_address_lookup_pkarr_PkarrPublisherBuilder, a_filter: *mut iroh_endpoint_info_AddrFilter) -> awiroh_Box<iroh_address_lookup_pkarr_PkarrPublisherBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_filter = unsafe { *Box::from_raw(a_filter) };
        let r = this.addr_filter(a_filter);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrPublisher_builder(a_pkarr_relay: *const awiroh_String) -> awiroh_Box<iroh_address_lookup_pkarr_PkarrPublisherBuilder> {
    crate::rt::sync(|| {
        let a_pkarr_relay = url::Url::parse(unsafe { (unsafe { &*a_pkarr_relay }).as_str() }).expect("invalid URL");
        let r = iroh::address_lookup::pkarr::PkarrPublisher::builder(a_pkarr_relay);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrPublisher_n0_dns() -> awiroh_Box<iroh_address_lookup_pkarr_PkarrPublisherBuilder> {
    crate::rt::sync(|| {
        let r = iroh::address_lookup::pkarr::PkarrPublisher::n0_dns();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrPublisher_update_endpoint_data(this: *const iroh_address_lookup_pkarr_PkarrPublisher, a_data: *const iroh_endpoint_info_EndpointData) {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let a_data = unsafe { &*a_data };
        this.update_endpoint_data(a_data);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrPublisher_clone(this: *const iroh_address_lookup_pkarr_PkarrPublisher) -> awiroh_Box<iroh_address_lookup_pkarr_PkarrPublisher> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrPublisher_AddressLookup_publish(this: *const iroh_address_lookup_pkarr_PkarrPublisher, a__data: *const iroh_endpoint_info_EndpointData) {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let a__data = unsafe { &*a__data };
        <iroh::address_lookup::pkarr::PkarrPublisher as iroh::address_lookup::AddressLookup>::publish(this, a__data);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrPublisher_AddressLookup_resolve(this: *const iroh_address_lookup_pkarr_PkarrPublisher, a__endpoint_id: iroh_PublicKey) -> awiroh_Box<crate::traits::awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr> {
    crate::rt::sync(|| {
        let a__endpoint_id = iroh_PublicKey_from(&a__endpoint_id);
        let this = unsafe { &*this };
        let r = <iroh::address_lookup::pkarr::PkarrPublisher as iroh::address_lookup::AddressLookup>::resolve(this, a__endpoint_id);
        match r { Some(x) => awiroh_Box::new(crate::traits::awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr(Box::pin(x))), None => awiroh_Box::null() }
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrResolverBuilder_dns_resolver(this: *mut iroh_address_lookup_pkarr_PkarrResolverBuilder, a_dns_resolver: *mut iroh_dns_DnsResolver) -> awiroh_Box<iroh_address_lookup_pkarr_PkarrResolverBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_dns_resolver = unsafe { *Box::from_raw(a_dns_resolver) };
        let r = this.dns_resolver(a_dns_resolver);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrResolver_builder(a_pkarr_relay: *const awiroh_String) -> awiroh_Box<iroh_address_lookup_pkarr_PkarrResolverBuilder> {
    crate::rt::sync(|| {
        let a_pkarr_relay = url::Url::parse(unsafe { (unsafe { &*a_pkarr_relay }).as_str() }).expect("invalid URL");
        let r = iroh::address_lookup::pkarr::PkarrResolver::builder(a_pkarr_relay);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrResolver_n0_dns() -> awiroh_Box<iroh_address_lookup_pkarr_PkarrResolverBuilder> {
    crate::rt::sync(|| {
        let r = iroh::address_lookup::pkarr::PkarrResolver::n0_dns();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrResolver_clone(this: *const iroh_address_lookup_pkarr_PkarrResolver) -> awiroh_Box<iroh_address_lookup_pkarr_PkarrResolver> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrResolver_AddressLookup_publish(this: *const iroh_address_lookup_pkarr_PkarrResolver, a__data: *const iroh_endpoint_info_EndpointData) {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let a__data = unsafe { &*a__data };
        <iroh::address_lookup::pkarr::PkarrResolver as iroh::address_lookup::AddressLookup>::publish(this, a__data);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrResolver_AddressLookup_resolve(this: *const iroh_address_lookup_pkarr_PkarrResolver, a__endpoint_id: iroh_PublicKey) -> awiroh_Box<crate::traits::awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr> {
    crate::rt::sync(|| {
        let a__endpoint_id = iroh_PublicKey_from(&a__endpoint_id);
        let this = unsafe { &*this };
        let r = <iroh::address_lookup::pkarr::PkarrResolver as iroh::address_lookup::AddressLookup>::resolve(this, a__endpoint_id);
        match r { Some(x) => awiroh_Box::new(crate::traits::awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr(Box::pin(x))), None => awiroh_Box::null() }
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrRelayClient_clone(this: *const iroh_address_lookup_pkarr_PkarrRelayClient) -> awiroh_Box<iroh_address_lookup_pkarr_PkarrRelayClient> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrRelayClientBuilder_build(this: *mut iroh_address_lookup_pkarr_PkarrRelayClientBuilder) -> awiroh_Box<iroh_address_lookup_pkarr_PkarrRelayClient> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.build();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrRelayClientBuilder_clone(this: *const iroh_address_lookup_pkarr_PkarrRelayClientBuilder) -> awiroh_Box<iroh_address_lookup_pkarr_PkarrRelayClientBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_Error_clone(this: *const iroh_address_lookup_Error) -> awiroh_Box<iroh_address_lookup_Error> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_Error_from_1(a_value: *mut iroh_address_lookup_Error) -> awiroh_Box<iroh_address_lookup_Error> {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::address_lookup::Error as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_Error_to_string(this: *const iroh_address_lookup_Error) -> awiroh_String {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_Item_new(a_endpoint_info: *const iroh_endpoint_info_EndpointInfo, a_provenance: *const awiroh_String, a_last_updated: awiroh_Option<u64>) -> awiroh_Box<iroh_address_lookup_Item> {
    crate::rt::sync(|| {
        let a_endpoint_info = iroh_endpoint_info_EndpointInfo_from(unsafe { &*a_endpoint_info });
        let a_provenance = unsafe { (unsafe { &*a_provenance }).as_str() }.to_owned();
        let a_last_updated = unsafe { (&a_last_updated).as_option() }.map(|x| *x);
        let r = iroh::address_lookup::Item::new(a_endpoint_info, Box::leak(a_provenance.into_boxed_str()), a_last_updated);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_Item_endpoint_id(this: *const iroh_address_lookup_Item) -> iroh_PublicKey {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.endpoint_id();
        iroh_PublicKey_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_Item_endpoint_info(this: *const iroh_address_lookup_Item) -> iroh_endpoint_info_EndpointInfo {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.endpoint_info();
        iroh_endpoint_info_EndpointInfo_to(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_Item_provenance(this: *const iroh_address_lookup_Item) -> awiroh_String {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.provenance();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_Item_last_updated(this: *const iroh_address_lookup_Item) -> awiroh_Option<u64> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.last_updated();
        awiroh_Option::new((r).map(|x| x))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_Item_to_endpoint_addr(this: *const iroh_address_lookup_Item) -> iroh_EndpointAddr {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.to_endpoint_addr();
        iroh_EndpointAddr_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_Item_into_endpoint_addr(this: *mut iroh_address_lookup_Item) -> iroh_EndpointAddr {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.into_endpoint_addr();
        iroh_EndpointAddr_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_Item_user_data(this: *const iroh_address_lookup_Item) -> awiroh_Box<iroh_endpoint_info_UserData> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.user_data();
        match r { Some(x) => awiroh_Box::new(x), None => awiroh_Box::null() }
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_Item_clone(this: *const iroh_address_lookup_Item) -> awiroh_Box<iroh_address_lookup_Item> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_Item_eq(this: *const iroh_address_lookup_Item, a_other: *mut iroh_address_lookup_Item) -> bool {
    crate::rt::sync(|| {
        let a_other = std::mem::ManuallyDrop::new(awiroh_Box(a_other));
        let a_other = unsafe { (&*a_other).as_ref() }.clone();
        let this = unsafe { &*this };
        let r = PartialEq::eq(this, &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_Item_from_0(a_value: *mut iroh_address_lookup_Item) -> awiroh_Box<iroh_address_lookup_Item> {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::address_lookup::Item as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_AddressLookupServices_set_addr_filter(this: *const iroh_address_lookup_AddressLookupServices, a_filter: *mut iroh_endpoint_info_AddrFilter) {
    crate::rt::sync(|| {
        let a_filter = unsafe { *Box::from_raw(a_filter) };
        let this = unsafe { &*this };
        this.set_addr_filter(a_filter);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_AddressLookupServices_add_AddressLookupAdapter(this: *const iroh_address_lookup_AddressLookupServices, a_service: *const crate::traits::iroh_address_lookup_AddressLookup_VTable) {
    crate::rt::sync(|| {
        let a_service = crate::traits::iroh_address_lookup_AddressLookup_Adapter(unsafe { *a_service });
        let this = unsafe { &*this };
        this.add(a_service);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_AddressLookupServices_add_DnsAddressLookup(this: *const iroh_address_lookup_AddressLookupServices, a_service: *mut iroh_address_lookup_dns_DnsAddressLookup) {
    crate::rt::sync(|| {
        let a_service = unsafe { *Box::from_raw(a_service) };
        let this = unsafe { &*this };
        this.add(a_service);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_AddressLookupServices_add_MemoryLookup(this: *const iroh_address_lookup_AddressLookupServices, a_service: *mut iroh_address_lookup_memory_MemoryLookup) {
    crate::rt::sync(|| {
        let a_service = unsafe { *Box::from_raw(a_service) };
        let this = unsafe { &*this };
        this.add(a_service);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_AddressLookupServices_add_PkarrPublisher(this: *const iroh_address_lookup_AddressLookupServices, a_service: *mut iroh_address_lookup_pkarr_PkarrPublisher) {
    crate::rt::sync(|| {
        let a_service = unsafe { *Box::from_raw(a_service) };
        let this = unsafe { &*this };
        this.add(a_service);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_AddressLookupServices_add_PkarrResolver(this: *const iroh_address_lookup_AddressLookupServices, a_service: *mut iroh_address_lookup_pkarr_PkarrResolver) {
    crate::rt::sync(|| {
        let a_service = unsafe { *Box::from_raw(a_service) };
        let this = unsafe { &*this };
        this.add(a_service);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_AddressLookupServices_add_boxed_AddressLookupAdapter(this: *const iroh_address_lookup_AddressLookupServices, a_service: *const crate::traits::iroh_address_lookup_AddressLookup_VTable) {
    crate::rt::sync(|| {
        let a_service = crate::traits::iroh_address_lookup_AddressLookup_Adapter(unsafe { *a_service });
        let this = unsafe { &*this };
        this.add_boxed(Box::new(a_service) as Box<dyn iroh::address_lookup::AddressLookup>);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_AddressLookupServices_add_boxed_DnsAddressLookup(this: *const iroh_address_lookup_AddressLookupServices, a_service: *mut iroh_address_lookup_dns_DnsAddressLookup) {
    crate::rt::sync(|| {
        let a_service = unsafe { *Box::from_raw(a_service) };
        let this = unsafe { &*this };
        this.add_boxed(Box::new(a_service) as Box<dyn iroh::address_lookup::AddressLookup>);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_AddressLookupServices_add_boxed_MemoryLookup(this: *const iroh_address_lookup_AddressLookupServices, a_service: *mut iroh_address_lookup_memory_MemoryLookup) {
    crate::rt::sync(|| {
        let a_service = unsafe { *Box::from_raw(a_service) };
        let this = unsafe { &*this };
        this.add_boxed(Box::new(a_service) as Box<dyn iroh::address_lookup::AddressLookup>);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_AddressLookupServices_add_boxed_PkarrPublisher(this: *const iroh_address_lookup_AddressLookupServices, a_service: *mut iroh_address_lookup_pkarr_PkarrPublisher) {
    crate::rt::sync(|| {
        let a_service = unsafe { *Box::from_raw(a_service) };
        let this = unsafe { &*this };
        this.add_boxed(Box::new(a_service) as Box<dyn iroh::address_lookup::AddressLookup>);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_AddressLookupServices_add_boxed_PkarrResolver(this: *const iroh_address_lookup_AddressLookupServices, a_service: *mut iroh_address_lookup_pkarr_PkarrResolver) {
    crate::rt::sync(|| {
        let a_service = unsafe { *Box::from_raw(a_service) };
        let this = unsafe { &*this };
        this.add_boxed(Box::new(a_service) as Box<dyn iroh::address_lookup::AddressLookup>);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_AddressLookupServices_is_empty(this: *const iroh_address_lookup_AddressLookupServices) -> bool {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.is_empty();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_AddressLookupServices_len(this: *const iroh_address_lookup_AddressLookupServices) -> usize {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.len();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_AddressLookupServices_clear(this: *const iroh_address_lookup_AddressLookupServices) {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        this.clear();
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_AddressLookupServices_resolve(this: *const iroh_address_lookup_AddressLookupServices, a_endpoint_id: iroh_PublicKey) -> awiroh_Box<crate::traits::awiroh_RStream_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed> {
    crate::rt::sync(|| {
        let a_endpoint_id = iroh_PublicKey_from(&a_endpoint_id);
        let this = unsafe { &*this };
        let r = this.resolve(a_endpoint_id);
        awiroh_Box::new(crate::traits::awiroh_RStream_awiroh_Result_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr_iroh_address_lookup_AddressLookupFailed(Box::pin(r)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_AddressLookupServices_default() -> awiroh_Box<iroh_address_lookup_AddressLookupServices> {
    crate::rt::sync(|| {
        let r = <iroh::address_lookup::AddressLookupServices as Default>::default();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_AddressLookupServices_clone(this: *const iroh_address_lookup_AddressLookupServices) -> awiroh_Box<iroh_address_lookup_AddressLookupServices> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointData_new(a_addrs: *const awiroh_Vec<iroh_TransportAddr>) -> awiroh_Box<iroh_endpoint_info_EndpointData> {
    crate::rt::sync(|| {
        let a_addrs = unsafe { (unsafe { &*a_addrs }).as_slice() }.iter().map(|x| iroh_TransportAddr_from(x)).collect::<Vec<_>>();
        let r = iroh::endpoint_info::EndpointData::new(a_addrs);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointData_with_user_data(this: *mut iroh_endpoint_info_EndpointData, a_user_data: *mut iroh_endpoint_info_UserData) -> awiroh_Box<iroh_endpoint_info_EndpointData> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_user_data = unsafe { *Box::from_raw(a_user_data) };
        let r = this.with_user_data(a_user_data);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointData_add_relay_url(this: *mut iroh_endpoint_info_EndpointData, a_relay_url: *mut iroh_RelayUrl) {
    crate::rt::sync(|| {
        let a_relay_url = unsafe { *Box::from_raw(a_relay_url) };
        let this = unsafe { &mut *this };
        this.add_relay_url(a_relay_url);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointData_add_ip_addrs(this: *mut iroh_endpoint_info_EndpointData, a_addresses: *const awiroh_Vec<std_net_SocketAddr>) {
    crate::rt::sync(|| {
        let a_addresses = unsafe { (unsafe { &*a_addresses }).as_slice() }.iter().map(|x| socket_addr_from_ffi(x)).collect::<Vec<_>>();
        let this = unsafe { &mut *this };
        this.add_ip_addrs(a_addresses);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointData_add_addrs(this: *mut iroh_endpoint_info_EndpointData, a_addrs: *const awiroh_Vec<iroh_TransportAddr>) {
    crate::rt::sync(|| {
        let a_addrs = unsafe { (unsafe { &*a_addrs }).as_slice() }.iter().map(|x| iroh_TransportAddr_from(x)).collect::<Vec<_>>();
        let this = unsafe { &mut *this };
        this.add_addrs(a_addrs);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointData_set_user_data(this: *mut iroh_endpoint_info_EndpointData, a_user_data: *mut iroh_endpoint_info_UserData) {
    crate::rt::sync(|| {
        let a_user_data = std::mem::ManuallyDrop::new(awiroh_Box(a_user_data));
        let a_user_data = if (&*a_user_data).is_null() { None } else { Some(unsafe { (&*a_user_data).as_ref() }.clone()) };
        let this = unsafe { &mut *this };
        this.set_user_data(a_user_data);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointData_clear_ip_addrs(this: *mut iroh_endpoint_info_EndpointData) {
    crate::rt::sync(|| {
        let this = unsafe { &mut *this };
        this.clear_ip_addrs();
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointData_clear_relay_urls(this: *mut iroh_endpoint_info_EndpointData) {
    crate::rt::sync(|| {
        let this = unsafe { &mut *this };
        this.clear_relay_urls();
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointData_relay_urls(this: *const iroh_endpoint_info_EndpointData) -> awiroh_Vec<awiroh_Box<iroh_RelayUrl>> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.relay_urls();
        awiroh_Vec::new(r.map(|x| awiroh_Box::new(x.clone())).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointData_user_data(this: *const iroh_endpoint_info_EndpointData) -> awiroh_Box<iroh_endpoint_info_UserData> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.user_data();
        match r { Some(x) => awiroh_Box::new(x.clone()), None => awiroh_Box::null() }
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointData_ip_addrs(this: *const iroh_endpoint_info_EndpointData) -> awiroh_Vec<std_net_SocketAddr> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.ip_addrs();
        awiroh_Vec::new(r.map(|x| socket_addr_to_ffi(x.clone())).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointData_addrs(this: *const iroh_endpoint_info_EndpointData) -> awiroh_Vec<iroh_TransportAddr> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.addrs();
        awiroh_Vec::new(r.map(|x| iroh_TransportAddr_to(x.clone())).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointData_has_addrs(this: *const iroh_endpoint_info_EndpointData) -> bool {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.has_addrs();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointData_clone(this: *const iroh_endpoint_info_EndpointData) -> awiroh_Box<iroh_endpoint_info_EndpointData> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointData_default() -> awiroh_Box<iroh_endpoint_info_EndpointData> {
    crate::rt::sync(|| {
        let r = <iroh::endpoint_info::EndpointData as Default>::default();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointData_eq(this: *const iroh_endpoint_info_EndpointData, a_other: *mut iroh_endpoint_info_EndpointData) -> bool {
    crate::rt::sync(|| {
        let a_other = std::mem::ManuallyDrop::new(awiroh_Box(a_other));
        let a_other = unsafe { (&*a_other).as_ref() }.clone();
        let this = unsafe { &*this };
        let r = PartialEq::eq(this, &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointData_from_0(a_value: *const awiroh_Vec<iroh_TransportAddr>) -> awiroh_Box<iroh_endpoint_info_EndpointData> {
    crate::rt::sync(|| {
        let a_value = unsafe { (unsafe { &*a_value }).as_slice() }.iter().map(|x| iroh_TransportAddr_from(x)).collect::<std::collections::BTreeSet<_>>();
        let r = <iroh::endpoint_info::EndpointData as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointData_from_1(a_value: *const awiroh_Vec<std_net_SocketAddr>) -> awiroh_Box<iroh_endpoint_info_EndpointData> {
    crate::rt::sync(|| {
        let a_value = unsafe { (unsafe { &*a_value }).as_slice() }.iter().map(|x| socket_addr_from_ffi(x)).collect::<std::collections::BTreeSet<_>>();
        let r = <iroh::endpoint_info::EndpointData as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointData_from_2(a_value: *const iroh_EndpointAddr) -> awiroh_Box<iroh_endpoint_info_EndpointData> {
    crate::rt::sync(|| {
        let a_value = iroh_EndpointAddr_from(unsafe { &*a_value });
        let r = <iroh::endpoint_info::EndpointData as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_AddrFilter_new(a_f: *const crate::traits::awiroh_Closure_iroh_endpoint_info_AddrFilter_new_f_VTable) -> awiroh_Box<iroh_endpoint_info_AddrFilter> {
    crate::rt::sync(|| {
        let a_f = crate::traits::awiroh_Closure_iroh_endpoint_info_AddrFilter_new_f(unsafe { *a_f });
        let r = iroh::endpoint_info::AddrFilter::new(move |a0| a_f.call(a0));
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_AddrFilter_unfiltered() -> awiroh_Box<iroh_endpoint_info_AddrFilter> {
    crate::rt::sync(|| {
        let r = iroh::endpoint_info::AddrFilter::unfiltered();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_AddrFilter_relay_only() -> awiroh_Box<iroh_endpoint_info_AddrFilter> {
    crate::rt::sync(|| {
        let r = iroh::endpoint_info::AddrFilter::relay_only();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_AddrFilter_ip_only() -> awiroh_Box<iroh_endpoint_info_AddrFilter> {
    crate::rt::sync(|| {
        let r = iroh::endpoint_info::AddrFilter::ip_only();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_AddrFilter_clone(this: *const iroh_endpoint_info_AddrFilter) -> awiroh_Box<iroh_endpoint_info_AddrFilter> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_AddrFilter_default() -> awiroh_Box<iroh_endpoint_info_AddrFilter> {
    crate::rt::sync(|| {
        let r = <iroh::endpoint_info::AddrFilter as Default>::default();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_UserData_clone(this: *const iroh_endpoint_info_UserData) -> awiroh_Box<iroh_endpoint_info_UserData> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_UserData_eq(this: *const iroh_endpoint_info_UserData, a_other: *mut iroh_endpoint_info_UserData) -> bool {
    crate::rt::sync(|| {
        let a_other = std::mem::ManuallyDrop::new(awiroh_Box(a_other));
        let a_other = unsafe { (&*a_other).as_ref() }.clone();
        let this = unsafe { &*this };
        let r = PartialEq::eq(this, &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_UserData_cmp(this: *const iroh_endpoint_info_UserData, a_other: *mut iroh_endpoint_info_UserData) -> i8 {
    crate::rt::sync(|| {
        let a_other = std::mem::ManuallyDrop::new(awiroh_Box(a_other));
        let a_other = unsafe { (&*a_other).as_ref() }.clone();
        let this = unsafe { &*this };
        let r = (Ord::cmp(this, &a_other) as i8);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_UserData_hash(this: *const iroh_endpoint_info_UserData) -> u64 {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = { use std::hash::{Hash, Hasher}; let mut h = std::collections::hash_map::DefaultHasher::new(); this.hash(&mut h); h.finish() };
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_UserData_try_from_0(a_value: *const awiroh_String) -> awiroh_Result<awiroh_Box<iroh_endpoint_info_UserData>, awiroh_Box<iroh_endpoint_info_MaxLengthExceededError>> {
    crate::rt::sync(|| {
        let a_value = unsafe { (unsafe { &*a_value }).as_str() }.to_owned();
        let r = <iroh::endpoint_info::UserData as TryFrom<_>>::try_from(a_value);
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_UserData_from_str(a_s: *const awiroh_String) -> awiroh_Result<awiroh_Box<iroh_endpoint_info_UserData>, awiroh_Box<iroh_endpoint_info_MaxLengthExceededError>> {
    crate::rt::sync(|| {
        let a_s = unsafe { (unsafe { &*a_s }).as_str() }.to_owned();
        let r = <iroh::endpoint_info::UserData as std::str::FromStr>::from_str(a_s.as_str());
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_UserData_to_string(this: *const iroh_endpoint_info_UserData) -> awiroh_String {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_MaxLengthExceededError_new() -> awiroh_Box<iroh_endpoint_info_MaxLengthExceededError> {
    crate::rt::sync(|| {
        let r = iroh::endpoint_info::MaxLengthExceededError::new();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_MaxLengthExceededError_from_0(a_value: *mut iroh_endpoint_info_MaxLengthExceededError) -> awiroh_Box<iroh_endpoint_info_MaxLengthExceededError> {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::endpoint_info::MaxLengthExceededError as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_MaxLengthExceededError_to_string(this: *const iroh_endpoint_info_MaxLengthExceededError) -> awiroh_String {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Path_id(this: *const iroh_endpoint_Path) -> iroh_endpoint_PathId {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.id();
        iroh_endpoint_PathId_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Path_remote_addr(this: *const iroh_endpoint_Path) -> iroh_TransportAddr {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.remote_addr();
        iroh_TransportAddr_to(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Path_local_addr(this: *const iroh_endpoint_Path) -> iroh_endpoint_LocalTransportAddr {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.local_addr();
        iroh_endpoint_LocalTransportAddr_to(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Path_is_selected(this: *const iroh_endpoint_Path) -> bool {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.is_selected();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Path_is_ip(this: *const iroh_endpoint_Path) -> bool {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.is_ip();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Path_is_relay(this: *const iroh_endpoint_Path) -> bool {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.is_relay();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Path_stats(this: *const iroh_endpoint_Path) -> iroh_endpoint_PathStats {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.stats();
        iroh_endpoint_PathStats_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Path_rtt(this: *const iroh_endpoint_Path) -> std_time_Duration {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.rtt();
        duration_to_ffi(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Path_clone(this: *const iroh_endpoint_Path) -> awiroh_Box<iroh_endpoint_Path> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathEventStream_next(this: *mut iroh_endpoint_PathEventStream, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this as *mut iroh_endpoint_PathEventStream);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = futures_util::StreamExt::next(this).await;
            awiroh_Option::new((r).map(|x| iroh_endpoint_PathEvent_to(x)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathList_len(this: *const iroh_endpoint_PathList) -> usize {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.len();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathList_is_empty(this: *const iroh_endpoint_PathList) -> bool {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.is_empty();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathList_iter(this: *const iroh_endpoint_PathList) -> awiroh_Box<iroh_endpoint_PathListIter> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.iter();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathList_get(this: *const iroh_endpoint_PathList, a_id: iroh_endpoint_PathId) -> awiroh_Box<iroh_endpoint_Path> {
    crate::rt::sync(|| {
        let a_id = iroh_endpoint_PathId_from(&a_id);
        let this = unsafe { &*this };
        let r = this.get(a_id);
        match r { Some(x) => awiroh_Box::new(x), None => awiroh_Box::null() }
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathList_clone(this: *const iroh_endpoint_PathList) -> awiroh_Box<iroh_endpoint_PathList> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathListIter_next(this: *mut iroh_endpoint_PathListIter) -> awiroh_Box<iroh_endpoint_Path> {
    crate::rt::sync(|| {
        let this = unsafe { &mut *this };
        let r = Iterator::next(this);
        match r { Some(x) => awiroh_Box::new(x), None => awiroh_Box::null() }
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathListStream_wait_closed(this: *mut iroh_endpoint_PathListStream, a_id: iroh_endpoint_PathId, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this as *mut iroh_endpoint_PathListStream);
        let a_id = iroh_endpoint_PathId_from(&a_id);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = this.wait_closed(a_id).await;
            match r { Some(x) => awiroh_Box::new(x.clone()), None => awiroh_Box::null() }
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathListStream_next(this: *mut iroh_endpoint_PathListStream, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this as *mut iroh_endpoint_PathListStream);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = futures_util::StreamExt::next(this).await;
            match r { Some(x) => awiroh_Box::new(x), None => awiroh_Box::null() }
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RemoteInfo_id(this: *const iroh_endpoint_RemoteInfo) -> iroh_PublicKey {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.id();
        iroh_PublicKey_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RemoteInfo_addrs(this: *const iroh_endpoint_RemoteInfo) -> awiroh_Vec<awiroh_Box<iroh_endpoint_TransportAddrInfo>> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.addrs();
        awiroh_Vec::new(r.map(|x| awiroh_Box::new(x.clone())).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RemoteInfo_into_addrs(this: *mut iroh_endpoint_RemoteInfo) -> awiroh_Vec<awiroh_Box<iroh_endpoint_TransportAddrInfo>> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.into_addrs();
        awiroh_Vec::new(r.map(|x| awiroh_Box::new(x)).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RemoteInfo_clone(this: *const iroh_endpoint_RemoteInfo) -> awiroh_Box<iroh_endpoint_RemoteInfo> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_TransportAddrInfo_addr(this: *const iroh_endpoint_TransportAddrInfo) -> iroh_TransportAddr {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.addr();
        iroh_TransportAddr_to(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_TransportAddrInfo_into_addr(this: *mut iroh_endpoint_TransportAddrInfo) -> iroh_TransportAddr {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.into_addr();
        iroh_TransportAddr_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_TransportAddrInfo_usage(this: *const iroh_endpoint_TransportAddrInfo) -> iroh_endpoint_TransportAddrUsage {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.usage();
        iroh_endpoint_TransportAddrUsage_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_TransportAddrInfo_clone(this: *const iroh_endpoint_TransportAddrInfo) -> awiroh_Box<iroh_endpoint_TransportAddrInfo> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_TransportAddrInfo_from_0(a_value: *mut iroh_endpoint_TransportAddrInfo) -> awiroh_Box<iroh_endpoint_TransportAddrInfo> {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::endpoint::TransportAddrInfo as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_BindOpts_set_prefix_len(this: *mut iroh_endpoint_BindOpts, a_prefix_len: u8) -> awiroh_Box<iroh_endpoint_BindOpts> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_prefix_len = *&a_prefix_len;
        let r = this.set_prefix_len(a_prefix_len);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_BindOpts_prefix_len(this: *const iroh_endpoint_BindOpts) -> u8 {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.prefix_len();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_BindOpts_set_is_required(this: *mut iroh_endpoint_BindOpts, a_is_required: bool) -> awiroh_Box<iroh_endpoint_BindOpts> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_is_required = *&a_is_required;
        let r = this.set_is_required(a_is_required);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_BindOpts_is_required(this: *const iroh_endpoint_BindOpts) -> bool {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.is_required();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_BindOpts_set_is_default_route(this: *mut iroh_endpoint_BindOpts, a_is_default_route: bool) -> awiroh_Box<iroh_endpoint_BindOpts> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_is_default_route = *&a_is_default_route;
        let r = this.set_is_default_route(a_is_default_route);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_BindOpts_is_default_route(this: *const iroh_endpoint_BindOpts) -> bool {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.is_default_route();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_BindOpts_clone(this: *const iroh_endpoint_BindOpts) -> awiroh_Box<iroh_endpoint_BindOpts> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_BindOpts_eq(this: *const iroh_endpoint_BindOpts, a_other: *mut iroh_endpoint_BindOpts) -> bool {
    crate::rt::sync(|| {
        let a_other = std::mem::ManuallyDrop::new(awiroh_Box(a_other));
        let a_other = unsafe { (&*a_other).as_ref() }.clone();
        let this = unsafe { &*this };
        let r = PartialEq::eq(this, &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_BindOpts_default() -> awiroh_Box<iroh_endpoint_BindOpts> {
    crate::rt::sync(|| {
        let r = <iroh::endpoint::BindOpts as Default>::default();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Accepting_remote_addr(this: *const iroh_endpoint_Accepting) -> iroh_endpoint_IncomingAddr {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.remote_addr();
        iroh_endpoint_IncomingAddr_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Accepting_alpn(this: *mut iroh_endpoint_Accepting, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this as *mut iroh_endpoint_Accepting);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = this.alpn().await;
            awiroh_Result::new(r.map(|v| awiroh_Vec::new((v).into_iter().map(|x| x).collect())).map_err(|e| iroh_endpoint_AlpnError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Accepting_await(this: *mut iroh_endpoint_Accepting, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        crate::rt::spawn(cb, user, async move {
            let r = this.await;
            awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_endpoint_ConnectingError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connecting_alpn(this: *mut iroh_endpoint_Connecting, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this as *mut iroh_endpoint_Connecting);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = this.alpn().await;
            awiroh_Result::new(r.map(|v| awiroh_Vec::new((v).into_iter().map(|x| x).collect())).map_err(|e| iroh_endpoint_AlpnError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connecting_remote_id(this: *const iroh_endpoint_Connecting) -> iroh_PublicKey {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.remote_id();
        iroh_PublicKey_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connecting_await(this: *mut iroh_endpoint_Connecting, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        crate::rt::spawn(cb, user, async move {
            let r = this.await;
            awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_endpoint_ConnectingError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_open_uni(this: *const iroh_endpoint_Connection, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = (&this).open_uni().await;
            awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_endpoint_ConnectionError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_open_bi(this: *const iroh_endpoint_Connection, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = (&this).open_bi().await;
            awiroh_Result::new(r.map(|v| { let (t0, t1) = v; awiroh_Tuple2 { _0: awiroh_Box::new(t0), _1: awiroh_Box::new(t1) } }).map_err(|e| iroh_endpoint_ConnectionError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_accept_uni(this: *const iroh_endpoint_Connection, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = (&this).accept_uni().await;
            awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_endpoint_ConnectionError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_accept_bi(this: *const iroh_endpoint_Connection, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = (&this).accept_bi().await;
            awiroh_Result::new(r.map(|v| { let (t0, t1) = v; awiroh_Tuple2 { _0: awiroh_Box::new(t0), _1: awiroh_Box::new(t1) } }).map_err(|e| iroh_endpoint_ConnectionError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_read_datagram(this: *const iroh_endpoint_Connection, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = (&this).read_datagram().await;
            awiroh_Result::new(r.map(|v| awiroh_Vec::new(Vec::from(v))).map_err(|e| iroh_endpoint_ConnectionError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_closed(this: *const iroh_endpoint_Connection, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = (&this).closed().await;
            iroh_endpoint_ConnectionError_to(r)
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_close_reason(this: *const iroh_endpoint_Connection) -> awiroh_Option<iroh_endpoint_ConnectionError> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.close_reason();
        awiroh_Option::new((r).map(|x| iroh_endpoint_ConnectionError_to(x)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_close(this: *const iroh_endpoint_Connection, a_error_code: iroh_endpoint_VarInt, a_reason_ptr: *const u8, a_reason_len: usize) {
    crate::rt::sync(|| {
        let a_error_code = iroh_endpoint_VarInt_from(&a_error_code);
        let this = unsafe { &*this };
        let a_reason = unsafe { slice_from_raw(a_reason_ptr, a_reason_len) };
        this.close(a_error_code, a_reason);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_send_datagram(this: *const iroh_endpoint_Connection, a_data: *const awiroh_Vec<u8>) -> awiroh_Result<awiroh_Unit, iroh_endpoint_SendDatagramError> {
    crate::rt::sync(|| {
        let a_data = bytes::Bytes::copy_from_slice(unsafe { (unsafe { &*a_data }).as_slice() });
        let this = unsafe { &*this };
        let r = this.send_datagram(a_data);
        awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| iroh_endpoint_SendDatagramError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_send_many_datagrams(this: *const iroh_endpoint_Connection, a_datagrams: *const awiroh_Vec<awiroh_Vec<u8>>) -> awiroh_Result<usize, iroh_endpoint_SendDatagramError> {
    crate::rt::sync(|| {
        let a_datagrams = unsafe { (unsafe { &*a_datagrams }).as_slice() }.iter().map(|x| bytes::Bytes::copy_from_slice(unsafe { (x).as_slice() })).collect::<Vec<_>>();
        let this = unsafe { &*this };
        let r = this.send_many_datagrams(&a_datagrams);
        awiroh_Result::new(r.map(|v| v).map_err(|e| iroh_endpoint_SendDatagramError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_send_datagram_wait(this: *const iroh_endpoint_Connection, a_data: *const awiroh_Vec<u8>, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_data = bytes::Bytes::copy_from_slice(unsafe { (unsafe { &*a_data }).as_slice() });
        crate::rt::spawn(cb, user, async move {
            let r = (&this).send_datagram_wait(a_data).await;
            awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| iroh_endpoint_SendDatagramError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_max_datagram_size(this: *const iroh_endpoint_Connection) -> awiroh_Option<usize> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.max_datagram_size();
        awiroh_Option::new((r).map(|x| x))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_datagram_send_buffer_space(this: *const iroh_endpoint_Connection) -> usize {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.datagram_send_buffer_space();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_rtt(this: *const iroh_endpoint_Connection, a_path_id: iroh_endpoint_PathId) -> awiroh_Option<std_time_Duration> {
    crate::rt::sync(|| {
        let a_path_id = iroh_endpoint_PathId_from(&a_path_id);
        let this = unsafe { &*this };
        let r = this.rtt(a_path_id);
        awiroh_Option::new((r).map(|x| duration_to_ffi(x)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_stats(this: *const iroh_endpoint_Connection) -> iroh_endpoint_ConnectionStats {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.stats();
        iroh_endpoint_ConnectionStats_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_congestion_state(this: *const iroh_endpoint_Connection, a_path_id: iroh_endpoint_PathId) -> awiroh_Box<iroh_endpoint_DynController> {
    crate::rt::sync(|| {
        let a_path_id = iroh_endpoint_PathId_from(&a_path_id);
        let this = unsafe { &*this };
        let r = this.congestion_state(a_path_id);
        match r { Some(x) => awiroh_Box::new(x), None => awiroh_Box::null() }
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_stable_id(this: *const iroh_endpoint_Connection) -> usize {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.stable_id();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_export_keying_material(this: *const iroh_endpoint_Connection, a_output_ptr: *mut u8, a_output_len: usize, a_label_ptr: *const u8, a_label_len: usize, a_context_ptr: *const u8, a_context_len: usize) -> awiroh_Result<awiroh_Unit, awiroh_Box<iroh_endpoint_ExportKeyingMaterialError>> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let a_output = unsafe { slice_from_raw_mut(a_output_ptr, a_output_len) };
        let a_label = unsafe { slice_from_raw(a_label_ptr, a_label_len) };
        let a_context = unsafe { slice_from_raw(a_context_ptr, a_context_len) };
        let r = this.export_keying_material(a_output, a_label, a_context);
        awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_set_max_concurrent_uni_streams(this: *const iroh_endpoint_Connection, a_count: iroh_endpoint_VarInt) {
    crate::rt::sync(|| {
        let a_count = iroh_endpoint_VarInt_from(&a_count);
        let this = unsafe { &*this };
        this.set_max_concurrent_uni_streams(a_count);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_set_receive_window(this: *const iroh_endpoint_Connection, a_receive_window: iroh_endpoint_VarInt) {
    crate::rt::sync(|| {
        let a_receive_window = iroh_endpoint_VarInt_from(&a_receive_window);
        let this = unsafe { &*this };
        this.set_receive_window(a_receive_window);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_set_max_concurrent_bi_streams(this: *const iroh_endpoint_Connection, a_count: iroh_endpoint_VarInt) {
    crate::rt::sync(|| {
        let a_count = iroh_endpoint_VarInt_from(&a_count);
        let this = unsafe { &*this };
        this.set_max_concurrent_bi_streams(a_count);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_alpn(this: *const iroh_endpoint_Connection) -> awiroh_Vec<u8> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.alpn();
        awiroh_Vec::new((r.to_vec()).into_iter().map(|x| x).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_remote_id(this: *const iroh_endpoint_Connection) -> iroh_PublicKey {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.remote_id();
        iroh_PublicKey_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_paths(this: *const iroh_endpoint_Connection) -> awiroh_Box<iroh_endpoint_PathList> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.paths();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_paths_stream(this: *const iroh_endpoint_Connection) -> awiroh_Box<iroh_endpoint_PathListStream> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.paths_stream();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_path_events(this: *const iroh_endpoint_Connection) -> awiroh_Box<iroh_endpoint_PathEventStream> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.path_events();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_side(this: *const iroh_endpoint_Connection) -> iroh_endpoint_Side {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.side();
        iroh_endpoint_Side_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_weak_handle(this: *const iroh_endpoint_Connection) -> awiroh_Box<iroh_endpoint_WeakConnectionHandle> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.weak_handle();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_clone(this: *const iroh_endpoint_Connection) -> awiroh_Box<iroh_endpoint_Connection> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Incoming_accept(this: *mut iroh_endpoint_Incoming) -> awiroh_Result<awiroh_Box<iroh_endpoint_Accepting>, iroh_endpoint_ConnectionError> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.accept();
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_endpoint_ConnectionError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Incoming_accept_with(this: *mut iroh_endpoint_Incoming, a_server_config: *const iroh_endpoint_ServerConfig) -> awiroh_Result<awiroh_Box<iroh_endpoint_Accepting>, iroh_endpoint_ConnectionError> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_server_config = std::sync::Arc::new(unsafe { (*a_server_config).clone() });
        let r = this.accept_with(a_server_config);
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_endpoint_ConnectionError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Incoming_refuse(this: *mut iroh_endpoint_Incoming) {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        this.refuse();
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Incoming_retry(this: *mut iroh_endpoint_Incoming) -> awiroh_Result<awiroh_Unit, awiroh_Box<iroh_endpoint_RetryError>> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.retry();
        awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Incoming_ignore(this: *mut iroh_endpoint_Incoming) {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        this.ignore();
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Incoming_local_addr(this: *const iroh_endpoint_Incoming) -> iroh_endpoint_LocalTransportAddr {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.local_addr();
        iroh_endpoint_LocalTransportAddr_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Incoming_remote_addr(this: *const iroh_endpoint_Incoming) -> iroh_endpoint_IncomingAddr {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.remote_addr();
        iroh_endpoint_IncomingAddr_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Incoming_remote_addr_validated(this: *const iroh_endpoint_Incoming) -> bool {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.remote_addr_validated();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Incoming_await(this: *mut iroh_endpoint_Incoming, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        crate::rt::spawn(cb, user, async move {
            let r = this.into_future().await;
            awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_endpoint_ConnectingError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RemoteEndpointIdError_new() -> awiroh_Box<iroh_endpoint_RemoteEndpointIdError> {
    crate::rt::sync(|| {
        let r = iroh::endpoint::RemoteEndpointIdError::new();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RemoteEndpointIdError_from_0(a_value: *mut iroh_endpoint_RemoteEndpointIdError) -> awiroh_Box<iroh_endpoint_RemoteEndpointIdError> {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::endpoint::RemoteEndpointIdError as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RemoteEndpointIdError_clone(this: *const iroh_endpoint_RemoteEndpointIdError) -> awiroh_Box<iroh_endpoint_RemoteEndpointIdError> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RemoteEndpointIdError_from_1(a_value: *mut iroh_endpoint_RemoteEndpointIdError) -> awiroh_Box<iroh_endpoint_RemoteEndpointIdError> {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::endpoint::RemoteEndpointIdError as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RemoteEndpointIdError_to_string(this: *const iroh_endpoint_RemoteEndpointIdError) -> awiroh_String {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RemoteEndpointIdError_from_2(a_value: *mut iroh_endpoint_RemoteEndpointIdError) -> awiroh_Box<iroh_endpoint_RemoteEndpointIdError> {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::endpoint::RemoteEndpointIdError as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RetryError_into_incoming(this: *mut iroh_endpoint_RetryError) -> awiroh_Box<iroh_endpoint_Incoming> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.into_incoming();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RetryError_from_0(a_value: *mut iroh_endpoint_RetryError) -> awiroh_Box<iroh_endpoint_RetryError> {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::endpoint::RetryError as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RetryError_to_string(this: *const iroh_endpoint_RetryError) -> awiroh_String {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_WeakConnectionHandle_upgrade(this: *const iroh_endpoint_WeakConnectionHandle) -> awiroh_Box<iroh_endpoint_Connection> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.upgrade();
        match r { Some(x) => awiroh_Box::new(x), None => awiroh_Box::null() }
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_WeakConnectionHandle_closed(this: *const iroh_endpoint_WeakConnectionHandle, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = (&this).closed().await;
            awiroh_Option::new((r).map(|x| iroh_endpoint_Closed_to(x)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_WeakConnectionHandle_clone(this: *const iroh_endpoint_WeakConnectionHandle) -> awiroh_Box<iroh_endpoint_WeakConnectionHandle> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_AckFrequencyConfig_ack_eliciting_threshold(this: *mut iroh_endpoint_AckFrequencyConfig, a_value: iroh_endpoint_VarInt) -> awiroh_Box<iroh_endpoint_AckFrequencyConfig> {
    crate::rt::sync(|| {
        let a_value = iroh_endpoint_VarInt_from(&a_value);
        let this = unsafe { &mut *this };
        let r = this.ack_eliciting_threshold(a_value);
        awiroh_Box::new(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_AckFrequencyConfig_max_ack_delay(this: *mut iroh_endpoint_AckFrequencyConfig, a_value: awiroh_Option<std_time_Duration>) -> awiroh_Box<iroh_endpoint_AckFrequencyConfig> {
    crate::rt::sync(|| {
        let a_value = unsafe { (&a_value).as_option() }.map(|x| duration_from_ffi(x));
        let this = unsafe { &mut *this };
        let r = this.max_ack_delay(a_value);
        awiroh_Box::new(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_AckFrequencyConfig_reordering_threshold(this: *mut iroh_endpoint_AckFrequencyConfig, a_value: iroh_endpoint_VarInt) -> awiroh_Box<iroh_endpoint_AckFrequencyConfig> {
    crate::rt::sync(|| {
        let a_value = iroh_endpoint_VarInt_from(&a_value);
        let this = unsafe { &mut *this };
        let r = this.reordering_threshold(a_value);
        awiroh_Box::new(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_AckFrequencyConfig_clone(this: *const iroh_endpoint_AckFrequencyConfig) -> awiroh_Box<iroh_endpoint_AckFrequencyConfig> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_AckFrequencyConfig_default() -> awiroh_Box<iroh_endpoint_AckFrequencyConfig> {
    crate::rt::sync(|| {
        let r = <iroh::endpoint::AckFrequencyConfig as Default>::default();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ClosedStream_default() -> awiroh_Box<iroh_endpoint_ClosedStream> {
    crate::rt::sync(|| {
        let r = <iroh::endpoint::ClosedStream as Default>::default();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ClosedStream_to_string(this: *const iroh_endpoint_ClosedStream) -> awiroh_String {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ClosedStream_clone(this: *const iroh_endpoint_ClosedStream) -> awiroh_Box<iroh_endpoint_ClosedStream> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ClosedStream_eq(this: *const iroh_endpoint_ClosedStream, a_other: *mut iroh_endpoint_ClosedStream) -> bool {
    crate::rt::sync(|| {
        let a_other = std::mem::ManuallyDrop::new(awiroh_Box(a_other));
        let a_other = unsafe { (&*a_other).as_ref() }.clone();
        let this = unsafe { &*this };
        let r = PartialEq::eq(this, &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ClosedStream_from_0(a_value: *mut iroh_endpoint_ClosedStream) -> awiroh_Box<iroh_endpoint_ClosedStream> {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::endpoint::ClosedStream as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_MtuDiscoveryConfig_interval(this: *mut iroh_endpoint_MtuDiscoveryConfig, a_value: std_time_Duration) -> awiroh_Box<iroh_endpoint_MtuDiscoveryConfig> {
    crate::rt::sync(|| {
        let a_value = duration_from_ffi(&a_value);
        let this = unsafe { &mut *this };
        let r = this.interval(a_value);
        awiroh_Box::new(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_MtuDiscoveryConfig_upper_bound(this: *mut iroh_endpoint_MtuDiscoveryConfig, a_value: u16) -> awiroh_Box<iroh_endpoint_MtuDiscoveryConfig> {
    crate::rt::sync(|| {
        let a_value = *&a_value;
        let this = unsafe { &mut *this };
        let r = this.upper_bound(a_value);
        awiroh_Box::new(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_MtuDiscoveryConfig_black_hole_cooldown(this: *mut iroh_endpoint_MtuDiscoveryConfig, a_value: std_time_Duration) -> awiroh_Box<iroh_endpoint_MtuDiscoveryConfig> {
    crate::rt::sync(|| {
        let a_value = duration_from_ffi(&a_value);
        let this = unsafe { &mut *this };
        let r = this.black_hole_cooldown(a_value);
        awiroh_Box::new(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_MtuDiscoveryConfig_minimum_change(this: *mut iroh_endpoint_MtuDiscoveryConfig, a_value: u16) -> awiroh_Box<iroh_endpoint_MtuDiscoveryConfig> {
    crate::rt::sync(|| {
        let a_value = *&a_value;
        let this = unsafe { &mut *this };
        let r = this.minimum_change(a_value);
        awiroh_Box::new(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_MtuDiscoveryConfig_clone(this: *const iroh_endpoint_MtuDiscoveryConfig) -> awiroh_Box<iroh_endpoint_MtuDiscoveryConfig> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_MtuDiscoveryConfig_default() -> awiroh_Box<iroh_endpoint_MtuDiscoveryConfig> {
    crate::rt::sync(|| {
        let r = <iroh::endpoint::MtuDiscoveryConfig as Default>::default();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfig_builder() -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let r = iroh::endpoint::QuicTransportConfig::builder();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfig_clone(this: *const iroh_endpoint_QuicTransportConfig) -> awiroh_Box<iroh_endpoint_QuicTransportConfig> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfig_default() -> awiroh_Box<iroh_endpoint_QuicTransportConfig> {
    crate::rt::sync(|| {
        let r = <iroh::endpoint::QuicTransportConfig as Default>::default();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_build(this: *mut iroh_endpoint_QuicTransportConfigBuilder) -> awiroh_Box<iroh_endpoint_QuicTransportConfig> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.build();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_max_concurrent_bidi_streams(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: iroh_endpoint_VarInt) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = iroh_endpoint_VarInt_from(&a_value);
        let r = this.max_concurrent_bidi_streams(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_max_concurrent_uni_streams(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: iroh_endpoint_VarInt) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = iroh_endpoint_VarInt_from(&a_value);
        let r = this.max_concurrent_uni_streams(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_max_idle_timeout(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: awiroh_Option<iroh_endpoint_IdleTimeout>) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = unsafe { (&a_value).as_option() }.map(|x| iroh_endpoint_IdleTimeout_from(x));
        let r = this.max_idle_timeout(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_stream_receive_window(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: iroh_endpoint_VarInt) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = iroh_endpoint_VarInt_from(&a_value);
        let r = this.stream_receive_window(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_receive_window(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: iroh_endpoint_VarInt) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = iroh_endpoint_VarInt_from(&a_value);
        let r = this.receive_window(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_send_window(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: u64) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = *&a_value;
        let r = this.send_window(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_send_fairness(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: bool) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = *&a_value;
        let r = this.send_fairness(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_packet_threshold(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: u32) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = *&a_value;
        let r = this.packet_threshold(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_time_threshold(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: f32) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = *&a_value;
        let r = this.time_threshold(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_initial_rtt(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: std_time_Duration) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = duration_from_ffi(&a_value);
        let r = this.initial_rtt(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_initial_mtu(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: u16) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = *&a_value;
        let r = this.initial_mtu(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_min_mtu(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: u16) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = *&a_value;
        let r = this.min_mtu(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_mtu_discovery_config(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: *mut iroh_endpoint_MtuDiscoveryConfig) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = std::mem::ManuallyDrop::new(awiroh_Box(a_value));
        let a_value = if (&*a_value).is_null() { None } else { Some(unsafe { (&*a_value).as_ref() }.clone()) };
        let r = this.mtu_discovery_config(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_pad_to_mtu(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: bool) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = *&a_value;
        let r = this.pad_to_mtu(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_ack_frequency_config(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: *mut iroh_endpoint_AckFrequencyConfig) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = std::mem::ManuallyDrop::new(awiroh_Box(a_value));
        let a_value = if (&*a_value).is_null() { None } else { Some(unsafe { (&*a_value).as_ref() }.clone()) };
        let r = this.ack_frequency_config(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_persistent_congestion_threshold(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: u32) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = *&a_value;
        let r = this.persistent_congestion_threshold(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_keep_alive_interval(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: std_time_Duration) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = duration_from_ffi(&a_value);
        let r = this.keep_alive_interval(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_crypto_buffer_size(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: usize) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = *&a_value;
        let r = this.crypto_buffer_size(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_allow_spin(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: bool) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = *&a_value;
        let r = this.allow_spin(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_datagram_receive_buffer_size(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: awiroh_Option<usize>) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = unsafe { (&a_value).as_option() }.map(|x| *x);
        let r = this.datagram_receive_buffer_size(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_datagram_send_buffer_size(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_value: usize) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = *&a_value;
        let r = this.datagram_send_buffer_size(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_congestion_controller_factory_ControllerFactoryAdapter(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_factory: *const crate::traits::iroh_endpoint_ControllerFactory_VTable) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_factory = crate::traits::iroh_endpoint_ControllerFactory_Adapter(unsafe { *a_factory });
        let r = this.congestion_controller_factory(std::sync::Arc::new(a_factory) as std::sync::Arc<dyn iroh::endpoint::ControllerFactory + Send + Sync + 'static>);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_congestion_controller_factory_CubicConfig(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_factory: *mut iroh_endpoint_CubicConfig) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_factory = unsafe { *Box::from_raw(a_factory) };
        let r = this.congestion_controller_factory(std::sync::Arc::new(a_factory) as std::sync::Arc<dyn iroh::endpoint::ControllerFactory + Send + Sync + 'static>);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_congestion_controller_factory_NewRenoConfig(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_factory: *mut iroh_endpoint_NewRenoConfig) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_factory = unsafe { *Box::from_raw(a_factory) };
        let r = this.congestion_controller_factory(std::sync::Arc::new(a_factory) as std::sync::Arc<dyn iroh::endpoint::ControllerFactory + Send + Sync + 'static>);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_congestion_controller_factory_Bbr3Config(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_factory: *mut iroh_endpoint_Bbr3Config) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_factory = unsafe { *Box::from_raw(a_factory) };
        let r = this.congestion_controller_factory(std::sync::Arc::new(a_factory) as std::sync::Arc<dyn iroh::endpoint::ControllerFactory + Send + Sync + 'static>);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_enable_segmentation_offload(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_enabled: bool) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_enabled = *&a_enabled;
        let r = this.enable_segmentation_offload(a_enabled);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_send_observed_address_reports(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_enabled: bool) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_enabled = *&a_enabled;
        let r = this.send_observed_address_reports(a_enabled);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_receive_observed_address_reports(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_enabled: bool) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_enabled = *&a_enabled;
        let r = this.receive_observed_address_reports(a_enabled);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_max_concurrent_multipath_paths(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_max_concurrent: u32) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_max_concurrent = *&a_max_concurrent;
        let r = this.max_concurrent_multipath_paths(a_max_concurrent);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_default_path_max_idle_timeout(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_timeout: std_time_Duration) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_timeout = duration_from_ffi(&a_timeout);
        let r = this.default_path_max_idle_timeout(a_timeout);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_default_path_keep_alive_interval(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_interval: std_time_Duration) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_interval = duration_from_ffi(&a_interval);
        let r = this.default_path_keep_alive_interval(a_interval);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_max_remote_nat_traversal_addresses(this: *mut iroh_endpoint_QuicTransportConfigBuilder, a_max_addresses: u8) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_max_addresses = *&a_max_addresses;
        let r = this.max_remote_nat_traversal_addresses(a_max_addresses);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_clone(this: *const iroh_endpoint_QuicTransportConfigBuilder) -> awiroh_Box<iroh_endpoint_QuicTransportConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RecvStream_read(this: *mut iroh_endpoint_RecvStream, a_buf_ptr: *mut u8, a_buf_len: usize, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this as *mut iroh_endpoint_RecvStream);
        let a_buf_ptr = crate::rt::SendPtr(a_buf_ptr as *mut u8);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let a_buf = unsafe { slice_from_raw_mut(a_buf_ptr.get(), a_buf_len) };
            let r = this.read(a_buf).await;
            awiroh_Result::new(r.map(|v| awiroh_Option::new((v).map(|x| x))).map_err(|e| iroh_endpoint_ReadError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RecvStream_read_exact(this: *mut iroh_endpoint_RecvStream, a_buf_ptr: *mut u8, a_buf_len: usize, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this as *mut iroh_endpoint_RecvStream);
        let a_buf_ptr = crate::rt::SendPtr(a_buf_ptr as *mut u8);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let a_buf = unsafe { slice_from_raw_mut(a_buf_ptr.get(), a_buf_len) };
            let r = this.read_exact(a_buf).await;
            awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| iroh_endpoint_ReadExactError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RecvStream_read_chunk(this: *mut iroh_endpoint_RecvStream, a_max_length: usize, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this as *mut iroh_endpoint_RecvStream);
        let a_max_length = *&a_max_length;
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = this.read_chunk(a_max_length).await;
            awiroh_Result::new(r.map(|v| awiroh_Option::new((v).map(|x| awiroh_Vec::new(Vec::from(x))))).map_err(|e| iroh_endpoint_ReadError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RecvStream_read_to_end(this: *mut iroh_endpoint_RecvStream, a_size_limit: usize, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this as *mut iroh_endpoint_RecvStream);
        let a_size_limit = *&a_size_limit;
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = this.read_to_end(a_size_limit).await;
            awiroh_Result::new(r.map(|v| awiroh_Vec::new((v).into_iter().map(|x| x).collect())).map_err(|e| iroh_endpoint_ReadToEndError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RecvStream_stop(this: *mut iroh_endpoint_RecvStream, a_error_code: iroh_endpoint_VarInt) -> awiroh_Result<awiroh_Unit, awiroh_Box<iroh_endpoint_ClosedStream>> {
    crate::rt::sync(|| {
        let a_error_code = iroh_endpoint_VarInt_from(&a_error_code);
        let this = unsafe { &mut *this };
        let r = this.stop(a_error_code);
        awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RecvStream_is_0rtt(this: *const iroh_endpoint_RecvStream) -> bool {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.is_0rtt();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RecvStream_id(this: *const iroh_endpoint_RecvStream) -> iroh_endpoint_StreamId {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.id();
        iroh_endpoint_StreamId_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RecvStream_bytes_read(this: *const iroh_endpoint_RecvStream) -> awiroh_Result<u64, awiroh_Box<iroh_endpoint_ClosedStream>> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.bytes_read();
        awiroh_Result::new(r.map(|v| v).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RecvStream_received_reset(this: *mut iroh_endpoint_RecvStream, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this as *mut iroh_endpoint_RecvStream);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = this.received_reset().await;
            awiroh_Result::new(r.map(|v| awiroh_Option::new((v).map(|x| iroh_endpoint_VarInt_to(x)))).map_err(|e| iroh_endpoint_ResetError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RecvStream_into_unordered(this: *mut iroh_endpoint_RecvStream) -> awiroh_Box<iroh_endpoint_UnorderedRecvStream> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.into_unordered();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RttEstimator_get(this: *const iroh_endpoint_RttEstimator) -> std_time_Duration {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.get();
        duration_to_ffi(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RttEstimator_conservative(this: *const iroh_endpoint_RttEstimator) -> std_time_Duration {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.conservative();
        duration_to_ffi(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RttEstimator_min(this: *const iroh_endpoint_RttEstimator) -> std_time_Duration {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.min();
        duration_to_ffi(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RttEstimator_clone(this: *const iroh_endpoint_RttEstimator) -> awiroh_Box<iroh_endpoint_RttEstimator> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_SendStream_write(this: *mut iroh_endpoint_SendStream, a_buf_ptr: *const u8, a_buf_len: usize, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this as *mut iroh_endpoint_SendStream);
        let a_buf_ptr = crate::rt::SendPtr(a_buf_ptr as *mut u8);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let a_buf = unsafe { slice_from_raw(a_buf_ptr.get(), a_buf_len) };
            let r = this.write(a_buf).await;
            awiroh_Result::new(r.map(|v| v).map_err(|e| iroh_endpoint_WriteError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_SendStream_write_all(this: *mut iroh_endpoint_SendStream, a_buf_ptr: *const u8, a_buf_len: usize, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this as *mut iroh_endpoint_SendStream);
        let a_buf_ptr = crate::rt::SendPtr(a_buf_ptr as *mut u8);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let a_buf = unsafe { slice_from_raw(a_buf_ptr.get(), a_buf_len) };
            let r = this.write_all(a_buf).await;
            awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| iroh_endpoint_WriteError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_SendStream_write_chunk(this: *mut iroh_endpoint_SendStream, a_buf: *const awiroh_Vec<u8>, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this as *mut iroh_endpoint_SendStream);
        let a_buf = bytes::Bytes::copy_from_slice(unsafe { (unsafe { &*a_buf }).as_slice() });
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = this.write_chunk(a_buf).await;
            awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| iroh_endpoint_WriteError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_SendStream_finish(this: *mut iroh_endpoint_SendStream) -> awiroh_Result<awiroh_Unit, awiroh_Box<iroh_endpoint_ClosedStream>> {
    crate::rt::sync(|| {
        let this = unsafe { &mut *this };
        let r = this.finish();
        awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_SendStream_reset(this: *mut iroh_endpoint_SendStream, a_error_code: iroh_endpoint_VarInt) -> awiroh_Result<awiroh_Unit, awiroh_Box<iroh_endpoint_ClosedStream>> {
    crate::rt::sync(|| {
        let a_error_code = iroh_endpoint_VarInt_from(&a_error_code);
        let this = unsafe { &mut *this };
        let r = this.reset(a_error_code);
        awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_SendStream_set_priority(this: *const iroh_endpoint_SendStream, a_priority: i32) -> awiroh_Result<awiroh_Unit, awiroh_Box<iroh_endpoint_ClosedStream>> {
    crate::rt::sync(|| {
        let a_priority = *&a_priority;
        let this = unsafe { &*this };
        let r = this.set_priority(a_priority);
        awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_SendStream_priority(this: *const iroh_endpoint_SendStream) -> awiroh_Result<i32, awiroh_Box<iroh_endpoint_ClosedStream>> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.priority();
        awiroh_Result::new(r.map(|v| v).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_SendStream_set_incremental(this: *const iroh_endpoint_SendStream, a_incremental: bool) -> awiroh_Result<awiroh_Unit, awiroh_Box<iroh_endpoint_ClosedStream>> {
    crate::rt::sync(|| {
        let a_incremental = *&a_incremental;
        let this = unsafe { &*this };
        let r = this.set_incremental(a_incremental);
        awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_SendStream_incremental(this: *const iroh_endpoint_SendStream) -> awiroh_Result<bool, awiroh_Box<iroh_endpoint_ClosedStream>> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.incremental();
        awiroh_Result::new(r.map(|v| v).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_SendStream_stopped(this: *const iroh_endpoint_SendStream, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = (&this).stopped().await;
            awiroh_Result::new(r.map(|v| awiroh_Option::new((v).map(|x| iroh_endpoint_VarInt_to(x)))).map_err(|e| iroh_endpoint_StoppedError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_SendStream_id(this: *const iroh_endpoint_SendStream) -> iroh_endpoint_StreamId {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.id();
        iroh_endpoint_StreamId_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_SendStream_clone(this: *const iroh_endpoint_SendStream) -> awiroh_Box<iroh_endpoint_SendStream> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ServerConfig_clone(this: *const iroh_endpoint_ServerConfig) -> awiroh_Box<iroh_endpoint_ServerConfig> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ServerConfigBuilder_build(this: *mut iroh_endpoint_ServerConfigBuilder) -> awiroh_Box<iroh_endpoint_ServerConfig> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.build();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ServerConfigBuilder_set_transport_config(this: *mut iroh_endpoint_ServerConfigBuilder, a_transport: *mut iroh_endpoint_QuicTransportConfig) -> awiroh_Box<iroh_endpoint_ServerConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_transport = unsafe { *Box::from_raw(a_transport) };
        let r = this.set_transport_config(a_transport);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ServerConfigBuilder_set_validation_token_config(this: *mut iroh_endpoint_ServerConfigBuilder, a_validation_token: *mut iroh_endpoint_ValidationTokenConfig) -> awiroh_Box<iroh_endpoint_ServerConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_validation_token = unsafe { *Box::from_raw(a_validation_token) };
        let r = this.set_validation_token_config(a_validation_token);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ServerConfigBuilder_set_retry_token_lifetime(this: *mut iroh_endpoint_ServerConfigBuilder, a_value: std_time_Duration) -> awiroh_Box<iroh_endpoint_ServerConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_value = duration_from_ffi(&a_value);
        let r = this.set_retry_token_lifetime(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ServerConfigBuilder_set_max_incoming(this: *mut iroh_endpoint_ServerConfigBuilder, a_max_incoming: usize) -> awiroh_Box<iroh_endpoint_ServerConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_max_incoming = *&a_max_incoming;
        let r = this.set_max_incoming(a_max_incoming);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ServerConfigBuilder_set_incoming_buffer_size(this: *mut iroh_endpoint_ServerConfigBuilder, a_incoming_buffer_size: u64) -> awiroh_Box<iroh_endpoint_ServerConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_incoming_buffer_size = *&a_incoming_buffer_size;
        let r = this.set_incoming_buffer_size(a_incoming_buffer_size);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ServerConfigBuilder_set_incoming_buffer_size_total(this: *mut iroh_endpoint_ServerConfigBuilder, a_incoming_buffer_size_total: u64) -> awiroh_Box<iroh_endpoint_ServerConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_incoming_buffer_size_total = *&a_incoming_buffer_size_total;
        let r = this.set_incoming_buffer_size_total(a_incoming_buffer_size_total);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ServerConfigBuilder_clone(this: *const iroh_endpoint_ServerConfigBuilder) -> awiroh_Box<iroh_endpoint_ServerConfigBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_TransportParameters_clone(this: *const iroh_endpoint_TransportParameters) -> awiroh_Box<iroh_endpoint_TransportParameters> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_TransportParameters_eq(this: *const iroh_endpoint_TransportParameters, a_other: *mut iroh_endpoint_TransportParameters) -> bool {
    crate::rt::sync(|| {
        let a_other = std::mem::ManuallyDrop::new(awiroh_Box(a_other));
        let a_other = unsafe { (&*a_other).as_ref() }.clone();
        let this = unsafe { &*this };
        let r = PartialEq::eq(this, &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_UnorderedRecvStream_read_chunk(this: *mut iroh_endpoint_UnorderedRecvStream, a_max_length: usize, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this as *mut iroh_endpoint_UnorderedRecvStream);
        let a_max_length = *&a_max_length;
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = this.read_chunk(a_max_length).await;
            awiroh_Result::new(r.map(|v| awiroh_Option::new((v).map(|x| iroh_endpoint_Chunk_to(&x)))).map_err(|e| iroh_endpoint_ReadError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_UnorderedRecvStream_id(this: *const iroh_endpoint_UnorderedRecvStream) -> iroh_endpoint_StreamId {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.id();
        iroh_endpoint_StreamId_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_UnorderedRecvStream_is_0rtt(this: *const iroh_endpoint_UnorderedRecvStream) -> bool {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.is_0rtt();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_UnorderedRecvStream_stop(this: *mut iroh_endpoint_UnorderedRecvStream, a_error_code: iroh_endpoint_VarInt) -> awiroh_Result<awiroh_Unit, awiroh_Box<iroh_endpoint_ClosedStream>> {
    crate::rt::sync(|| {
        let a_error_code = iroh_endpoint_VarInt_from(&a_error_code);
        let this = unsafe { &mut *this };
        let r = this.stop(a_error_code);
        awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_UnorderedRecvStream_received_reset(this: *mut iroh_endpoint_UnorderedRecvStream, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = crate::rt::SendPtr(this as *mut iroh_endpoint_UnorderedRecvStream);
        crate::rt::spawn(cb, user, async move {
            let this = unsafe { &mut *this.get() };
            let r = this.received_reset().await;
            awiroh_Result::new(r.map(|v| awiroh_Option::new((v).map(|x| iroh_endpoint_VarInt_to(x)))).map_err(|e| iroh_endpoint_ResetError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_UnsupportedVersion_from_0(a_value: *mut iroh_endpoint_UnsupportedVersion) -> awiroh_Box<iroh_endpoint_UnsupportedVersion> {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::endpoint::UnsupportedVersion as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ValidationTokenConfig_lifetime(this: *mut iroh_endpoint_ValidationTokenConfig, a_value: std_time_Duration) -> awiroh_Box<iroh_endpoint_ValidationTokenConfig> {
    crate::rt::sync(|| {
        let a_value = duration_from_ffi(&a_value);
        let this = unsafe { &mut *this };
        let r = this.lifetime(a_value);
        awiroh_Box::new(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ValidationTokenConfig_sent(this: *mut iroh_endpoint_ValidationTokenConfig, a_value: u32) -> awiroh_Box<iroh_endpoint_ValidationTokenConfig> {
    crate::rt::sync(|| {
        let a_value = *&a_value;
        let this = unsafe { &mut *this };
        let r = this.sent(a_value);
        awiroh_Box::new(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ValidationTokenConfig_clone(this: *const iroh_endpoint_ValidationTokenConfig) -> awiroh_Box<iroh_endpoint_ValidationTokenConfig> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ValidationTokenConfig_default() -> awiroh_Box<iroh_endpoint_ValidationTokenConfig> {
    crate::rt::sync(|| {
        let r = <iroh::endpoint::ValidationTokenConfig as Default>::default();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarIntBoundsExceeded_clone(this: *const iroh_endpoint_VarIntBoundsExceeded) -> awiroh_Box<iroh_endpoint_VarIntBoundsExceeded> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarIntBoundsExceeded_eq(this: *const iroh_endpoint_VarIntBoundsExceeded, a_other: *mut iroh_endpoint_VarIntBoundsExceeded) -> bool {
    crate::rt::sync(|| {
        let a_other = std::mem::ManuallyDrop::new(awiroh_Box(a_other));
        let a_other = unsafe { (&*a_other).as_ref() }.clone();
        let this = unsafe { &*this };
        let r = PartialEq::eq(this, &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarIntBoundsExceeded_to_string(this: *const iroh_endpoint_VarIntBoundsExceeded) -> awiroh_String {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarIntBoundsExceeded_from_0(a_value: *mut iroh_endpoint_VarIntBoundsExceeded) -> awiroh_Box<iroh_endpoint_VarIntBoundsExceeded> {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::endpoint::VarIntBoundsExceeded as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_new_Empty() -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let r = iroh::endpoint::Builder::new(iroh::endpoint::presets::Empty);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_new_Minimal() -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let r = iroh::endpoint::Builder::new(iroh::endpoint::presets::Minimal);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_new_N0() -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let r = iroh::endpoint::Builder::new(iroh::endpoint::presets::N0);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_new_N0DisableRelay() -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let r = iroh::endpoint::Builder::new(iroh::endpoint::presets::N0DisableRelay);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_new_PresetAdapter(a_preset: *const crate::traits::iroh_endpoint_presets_Preset_VTable) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let a_preset = crate::traits::iroh_endpoint_presets_Preset_Adapter(unsafe { *a_preset });
        let r = iroh::endpoint::Builder::new(a_preset);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_new_IrohServicesPreset(a_preset: *mut iroh_services_IrohServicesPreset) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let a_preset = unsafe { *Box::from_raw(a_preset) };
        let r = iroh::endpoint::Builder::new(a_preset);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_preset_Empty(this: *mut iroh_endpoint_Builder) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.preset(iroh::endpoint::presets::Empty);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_preset_Minimal(this: *mut iroh_endpoint_Builder) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.preset(iroh::endpoint::presets::Minimal);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_preset_N0(this: *mut iroh_endpoint_Builder) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.preset(iroh::endpoint::presets::N0);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_preset_N0DisableRelay(this: *mut iroh_endpoint_Builder) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.preset(iroh::endpoint::presets::N0DisableRelay);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_preset_PresetAdapter(this: *mut iroh_endpoint_Builder, a_preset: *const crate::traits::iroh_endpoint_presets_Preset_VTable) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_preset = crate::traits::iroh_endpoint_presets_Preset_Adapter(unsafe { *a_preset });
        let r = this.preset(a_preset);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_preset_IrohServicesPreset(this: *mut iroh_endpoint_Builder, a_preset: *mut iroh_services_IrohServicesPreset) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_preset = unsafe { *Box::from_raw(a_preset) };
        let r = this.preset(a_preset);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_empty() -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let r = iroh::endpoint::Builder::empty();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_bind(this: *mut iroh_endpoint_Builder, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        crate::rt::spawn(cb, user, async move {
            let r = this.bind().await;
            awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_endpoint_BindError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_bind_addr(this: *mut iroh_endpoint_Builder, a_addr: std_net_SocketAddr) -> awiroh_Result<awiroh_Box<iroh_endpoint_Builder>, iroh_endpoint_InvalidSocketAddr> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_addr = socket_addr_from_ffi(&a_addr);
        let r = this.bind_addr(a_addr);
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_endpoint_InvalidSocketAddr_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_bind_addr_with_opts(this: *mut iroh_endpoint_Builder, a_addr: std_net_SocketAddr, a_opts: *mut iroh_endpoint_BindOpts) -> awiroh_Result<awiroh_Box<iroh_endpoint_Builder>, iroh_endpoint_InvalidSocketAddr> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_addr = socket_addr_from_ffi(&a_addr);
        let a_opts = unsafe { *Box::from_raw(a_opts) };
        let r = this.bind_addr_with_opts(a_addr, a_opts);
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_endpoint_InvalidSocketAddr_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_clear_ip_transports(this: *mut iroh_endpoint_Builder) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.clear_ip_transports();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_clear_relay_transports(this: *mut iroh_endpoint_Builder) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.clear_relay_transports();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_secret_key(this: *mut iroh_endpoint_Builder, a_secret_key: *mut iroh_SecretKey) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_secret_key = unsafe { *Box::from_raw(a_secret_key) };
        let r = this.secret_key(a_secret_key);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_alpns(this: *mut iroh_endpoint_Builder, a_alpn_protocols: *const awiroh_Vec<awiroh_Vec<u8>>) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_alpn_protocols = unsafe { (unsafe { &*a_alpn_protocols }).as_slice() }.iter().map(|x| unsafe { (x).as_slice() }.iter().map(|x| *x).collect::<Vec<_>>()).collect::<Vec<_>>();
        let r = this.alpns(a_alpn_protocols);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_relay_mode(this: *mut iroh_endpoint_Builder, a_relay_mode: *const iroh_endpoint_RelayMode) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_relay_mode = iroh_endpoint_RelayMode_from(unsafe { &*a_relay_mode });
        let r = this.relay_mode(a_relay_mode);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_min_relay_protocol_version(this: *mut iroh_endpoint_Builder, a_version: iroh_RelayProtocolVersion) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_version = iroh_RelayProtocolVersion_from(&a_version);
        let r = this.min_relay_protocol_version(a_version);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_clear_address_lookup(this: *mut iroh_endpoint_Builder) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.clear_address_lookup();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_address_lookup_AddressLookupBuilderAdapter(this: *mut iroh_endpoint_Builder, a_address_lookup: *const crate::traits::iroh_address_lookup_AddressLookupBuilder_VTable) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_address_lookup = crate::traits::iroh_address_lookup_AddressLookupBuilder_Adapter(unsafe { *a_address_lookup });
        let r = this.address_lookup(a_address_lookup);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_address_lookup_AddressLookupAdapter(this: *mut iroh_endpoint_Builder, a_address_lookup: *const crate::traits::iroh_address_lookup_AddressLookup_VTable) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_address_lookup = crate::traits::iroh_address_lookup_AddressLookup_Adapter(unsafe { *a_address_lookup });
        let r = this.address_lookup(a_address_lookup);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_address_lookup_DnsAddressLookup(this: *mut iroh_endpoint_Builder, a_address_lookup: *mut iroh_address_lookup_dns_DnsAddressLookup) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_address_lookup = unsafe { *Box::from_raw(a_address_lookup) };
        let r = this.address_lookup(a_address_lookup);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_address_lookup_DnsAddressLookupBuilder(this: *mut iroh_endpoint_Builder, a_address_lookup: *mut iroh_address_lookup_dns_DnsAddressLookupBuilder) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_address_lookup = unsafe { *Box::from_raw(a_address_lookup) };
        let r = this.address_lookup(a_address_lookup);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_address_lookup_MemoryLookup(this: *mut iroh_endpoint_Builder, a_address_lookup: *mut iroh_address_lookup_memory_MemoryLookup) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_address_lookup = unsafe { *Box::from_raw(a_address_lookup) };
        let r = this.address_lookup(a_address_lookup);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_address_lookup_PkarrPublisherBuilder(this: *mut iroh_endpoint_Builder, a_address_lookup: *mut iroh_address_lookup_pkarr_PkarrPublisherBuilder) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_address_lookup = unsafe { *Box::from_raw(a_address_lookup) };
        let r = this.address_lookup(a_address_lookup);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_address_lookup_PkarrPublisher(this: *mut iroh_endpoint_Builder, a_address_lookup: *mut iroh_address_lookup_pkarr_PkarrPublisher) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_address_lookup = unsafe { *Box::from_raw(a_address_lookup) };
        let r = this.address_lookup(a_address_lookup);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_address_lookup_PkarrResolverBuilder(this: *mut iroh_endpoint_Builder, a_address_lookup: *mut iroh_address_lookup_pkarr_PkarrResolverBuilder) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_address_lookup = unsafe { *Box::from_raw(a_address_lookup) };
        let r = this.address_lookup(a_address_lookup);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_address_lookup_PkarrResolver(this: *mut iroh_endpoint_Builder, a_address_lookup: *mut iroh_address_lookup_pkarr_PkarrResolver) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_address_lookup = unsafe { *Box::from_raw(a_address_lookup) };
        let r = this.address_lookup(a_address_lookup);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_addr_filter(this: *mut iroh_endpoint_Builder, a_filter: *mut iroh_endpoint_info_AddrFilter) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_filter = unsafe { *Box::from_raw(a_filter) };
        let r = this.addr_filter(a_filter);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_clear_addr_filter(this: *mut iroh_endpoint_Builder) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.clear_addr_filter();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_user_data_for_address_lookup(this: *mut iroh_endpoint_Builder, a_user_data: *mut iroh_endpoint_info_UserData) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_user_data = unsafe { *Box::from_raw(a_user_data) };
        let r = this.user_data_for_address_lookup(a_user_data);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_external_addr(this: *mut iroh_endpoint_Builder, a_addr: std_net_SocketAddr) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_addr = socket_addr_from_ffi(&a_addr);
        let r = this.external_addr(a_addr);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_transport_config(this: *mut iroh_endpoint_Builder, a_transport_config: *mut iroh_endpoint_QuicTransportConfig) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_transport_config = unsafe { *Box::from_raw(a_transport_config) };
        let r = this.transport_config(a_transport_config);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_dns_resolver(this: *mut iroh_endpoint_Builder, a_dns_resolver: *mut iroh_dns_DnsResolver) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_dns_resolver = unsafe { *Box::from_raw(a_dns_resolver) };
        let r = this.dns_resolver(a_dns_resolver);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_proxy_url(this: *mut iroh_endpoint_Builder, a_url: *const awiroh_String) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_url = url::Url::parse(unsafe { (unsafe { &*a_url }).as_str() }).expect("invalid URL");
        let r = this.proxy_url(a_url);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_proxy_from_env(this: *mut iroh_endpoint_Builder) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.proxy_from_env();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_ca_tls_config(this: *mut iroh_endpoint_Builder, a_ca_tls_config: *mut iroh_tls_CaTlsConfig) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_ca_tls_config = unsafe { *Box::from_raw(a_ca_tls_config) };
        let r = this.ca_tls_config(a_ca_tls_config);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_ca_roots_config(this: *mut iroh_endpoint_Builder, a_ca_roots_config: *mut iroh_tls_CaTlsConfig) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_ca_roots_config = unsafe { *Box::from_raw(a_ca_roots_config) };
        let r = this.ca_roots_config(a_ca_roots_config);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_keylog(this: *mut iroh_endpoint_Builder, a_keylog: bool) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_keylog = *&a_keylog;
        let r = this.keylog(a_keylog);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_max_tls_tickets(this: *mut iroh_endpoint_Builder, a_n: usize) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_n = *&a_n;
        let r = this.max_tls_tickets(a_n);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_hooks_EndpointHooksAdapter(this: *mut iroh_endpoint_Builder, a_hooks: *const crate::traits::iroh_endpoint_EndpointHooks_VTable) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_hooks = crate::traits::iroh_endpoint_EndpointHooks_Adapter(unsafe { *a_hooks });
        let r = this.hooks(a_hooks);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_net_report_config(this: *mut iroh_endpoint_Builder, a_config: iroh_endpoint_NetReportConfig) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_config = iroh_endpoint_NetReportConfig_from(&a_config);
        let r = this.net_report_config(a_config);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_builder_Empty() -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let r = iroh::endpoint::Endpoint::builder(iroh::endpoint::presets::Empty);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_builder_Minimal() -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let r = iroh::endpoint::Endpoint::builder(iroh::endpoint::presets::Minimal);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_builder_N0() -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let r = iroh::endpoint::Endpoint::builder(iroh::endpoint::presets::N0);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_builder_N0DisableRelay() -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let r = iroh::endpoint::Endpoint::builder(iroh::endpoint::presets::N0DisableRelay);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_builder_PresetAdapter(a_preset: *const crate::traits::iroh_endpoint_presets_Preset_VTable) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let a_preset = crate::traits::iroh_endpoint_presets_Preset_Adapter(unsafe { *a_preset });
        let r = iroh::endpoint::Endpoint::builder(a_preset);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_builder_IrohServicesPreset(a_preset: *mut iroh_services_IrohServicesPreset) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let a_preset = unsafe { *Box::from_raw(a_preset) };
        let r = iroh::endpoint::Endpoint::builder(a_preset);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_bind_Empty(cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        crate::rt::spawn(cb, user, async move {
            let r = iroh::endpoint::Endpoint::bind(iroh::endpoint::presets::Empty).await;
            awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_endpoint_BindError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_bind_Minimal(cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        crate::rt::spawn(cb, user, async move {
            let r = iroh::endpoint::Endpoint::bind(iroh::endpoint::presets::Minimal).await;
            awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_endpoint_BindError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_bind_N0(cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        crate::rt::spawn(cb, user, async move {
            let r = iroh::endpoint::Endpoint::bind(iroh::endpoint::presets::N0).await;
            awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_endpoint_BindError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_bind_N0DisableRelay(cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        crate::rt::spawn(cb, user, async move {
            let r = iroh::endpoint::Endpoint::bind(iroh::endpoint::presets::N0DisableRelay).await;
            awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_endpoint_BindError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_bind_PresetAdapter(a_preset: *const crate::traits::iroh_endpoint_presets_Preset_VTable, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let a_preset = crate::traits::iroh_endpoint_presets_Preset_Adapter(unsafe { *a_preset });
        crate::rt::spawn(cb, user, async move {
            let r = iroh::endpoint::Endpoint::bind(a_preset).await;
            awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_endpoint_BindError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_bind_IrohServicesPreset(a_preset: *mut iroh_services_IrohServicesPreset, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let a_preset = unsafe { *Box::from_raw(a_preset) };
        crate::rt::spawn(cb, user, async move {
            let r = iroh::endpoint::Endpoint::bind(a_preset).await;
            awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_endpoint_BindError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_set_alpns(this: *const iroh_endpoint_Endpoint, a_alpns: *const awiroh_Vec<awiroh_Vec<u8>>) {
    crate::rt::sync(|| {
        let a_alpns = unsafe { (unsafe { &*a_alpns }).as_slice() }.iter().map(|x| unsafe { (x).as_slice() }.iter().map(|x| *x).collect::<Vec<_>>()).collect::<Vec<_>>();
        let this = unsafe { &*this };
        this.set_alpns(a_alpns);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_remove_relay(this: *const iroh_endpoint_Endpoint, a_relay: *const iroh_RelayUrl, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_relay = unsafe { (*a_relay).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = (&this).remove_relay(&a_relay).await;
            awiroh_Option::new((r).map(|x| iroh_RelayConfig_to((*x).clone())))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_add_external_addr(this: *const iroh_endpoint_Endpoint, a_addr: std_net_SocketAddr, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_addr = socket_addr_from_ffi(&a_addr);
        crate::rt::spawn(cb, user, async move {
            let r = (&this).add_external_addr(a_addr).await;
            let _ = r; awiroh_Unit::default()
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_remove_external_addr(this: *const iroh_endpoint_Endpoint, a_addr: std_net_SocketAddr, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_addr = socket_addr_from_ffi(&a_addr);
        crate::rt::spawn(cb, user, async move {
            let r = (&this).remove_external_addr(&a_addr).await;
            r
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_connect(this: *const iroh_endpoint_Endpoint, a_endpoint_addr: *const iroh_EndpointAddr, a_alpn_ptr: *const u8, a_alpn_len: usize, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_endpoint_addr = iroh_EndpointAddr_from(unsafe { &*a_endpoint_addr });
        let a_alpn_ptr = crate::rt::SendPtr(a_alpn_ptr as *mut u8);
        crate::rt::spawn(cb, user, async move {
            let a_alpn = unsafe { slice_from_raw(a_alpn_ptr.get(), a_alpn_len) };
            let r = (&this).connect(a_endpoint_addr, a_alpn).await;
            awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_endpoint_ConnectError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_connect_with_opts(this: *const iroh_endpoint_Endpoint, a_endpoint_addr: *const iroh_EndpointAddr, a_alpn_ptr: *const u8, a_alpn_len: usize, a_options: *mut iroh_endpoint_ConnectOptions, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_endpoint_addr = iroh_EndpointAddr_from(unsafe { &*a_endpoint_addr });
        let a_alpn_ptr = crate::rt::SendPtr(a_alpn_ptr as *mut u8);
        let a_options = unsafe { *Box::from_raw(a_options) };
        crate::rt::spawn(cb, user, async move {
            let a_alpn = unsafe { slice_from_raw(a_alpn_ptr.get(), a_alpn_len) };
            let r = (&this).connect_with_opts(a_endpoint_addr, a_alpn, a_options).await;
            awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_endpoint_ConnectWithOptsError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_accept(this: *const iroh_endpoint_Endpoint, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = (&this).accept().await;
            match r { Some(x) => awiroh_Box::new(x), None => awiroh_Box::null() }
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_secret_key(this: *const iroh_endpoint_Endpoint) -> awiroh_Box<iroh_SecretKey> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.secret_key();
        awiroh_Box::new(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_id(this: *const iroh_endpoint_Endpoint) -> iroh_PublicKey {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.id();
        iroh_PublicKey_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_addr(this: *const iroh_endpoint_Endpoint) -> iroh_EndpointAddr {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.addr();
        iroh_EndpointAddr_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_watch_addr(this: *const iroh_endpoint_Endpoint) -> awiroh_Box<crate::traits::awiroh_Watcher_iroh_EndpointAddr> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.watch_addr();
        awiroh_Box::new(crate::traits::awiroh_Watcher_iroh_EndpointAddr(Box::new(r)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_online(this: *const iroh_endpoint_Endpoint, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = (&this).online().await;
            let _ = r; awiroh_Unit::default()
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_home_relay_status(this: *const iroh_endpoint_Endpoint) -> awiroh_Box<crate::traits::awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.home_relay_status();
        awiroh_Box::new(crate::traits::awiroh_Watcher_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(Box::new(r)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_net_report(this: *const iroh_endpoint_Endpoint) -> awiroh_Box<crate::traits::awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.net_report();
        awiroh_Box::new(crate::traits::awiroh_Watcher_awiroh_Option_iroh_unstable_net_report_NetReport(Box::new(r)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_bound_sockets(this: *const iroh_endpoint_Endpoint) -> awiroh_Vec<std_net_SocketAddr> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.bound_sockets();
        awiroh_Vec::new((r).into_iter().map(|x| socket_addr_to_ffi(x)).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_dns_resolver(this: *const iroh_endpoint_Endpoint) -> awiroh_Result<awiroh_Box<iroh_dns_DnsResolver>, iroh_endpoint_EndpointError> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.dns_resolver();
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v.clone())).map_err(|e| iroh_endpoint_EndpointError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_address_lookup(this: *const iroh_endpoint_Endpoint) -> awiroh_Result<awiroh_Box<iroh_address_lookup_AddressLookupServices>, iroh_endpoint_EndpointError> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.address_lookup();
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v.clone())).map_err(|e| iroh_endpoint_EndpointError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_metrics(this: *const iroh_endpoint_Endpoint) -> iroh_metrics_EndpointMetrics {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.metrics();
        iroh_metrics_EndpointMetrics_to(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_remote_info(this: *const iroh_endpoint_Endpoint, a_endpoint_id: iroh_PublicKey, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_endpoint_id = iroh_PublicKey_from(&a_endpoint_id);
        crate::rt::spawn(cb, user, async move {
            let r = (&this).remote_info(a_endpoint_id).await;
            match r { Some(x) => awiroh_Box::new(x), None => awiroh_Box::null() }
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_network_change(this: *const iroh_endpoint_Endpoint, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = (&this).network_change().await;
            let _ = r; awiroh_Unit::default()
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_set_user_data_for_address_lookup(this: *const iroh_endpoint_Endpoint, a_user_data: *mut iroh_endpoint_info_UserData) {
    crate::rt::sync(|| {
        let a_user_data = std::mem::ManuallyDrop::new(awiroh_Box(a_user_data));
        let a_user_data = if (&*a_user_data).is_null() { None } else { Some(unsafe { (&*a_user_data).as_ref() }.clone()) };
        let this = unsafe { &*this };
        this.set_user_data_for_address_lookup(a_user_data);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_close(this: *const iroh_endpoint_Endpoint, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = (&this).close().await;
            let _ = r; awiroh_Unit::default()
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_is_closed(this: *const iroh_endpoint_Endpoint) -> bool {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.is_closed();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_closed(this: *const iroh_endpoint_Endpoint) -> awiroh_Box<iroh_endpoint_EndpointClosed> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.closed();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_create_server_config_builder(this: *const iroh_endpoint_Endpoint, a_alpns: *const awiroh_Vec<awiroh_Vec<u8>>) -> awiroh_Box<iroh_endpoint_ServerConfigBuilder> {
    crate::rt::sync(|| {
        let a_alpns = unsafe { (unsafe { &*a_alpns }).as_slice() }.iter().map(|x| unsafe { (x).as_slice() }.iter().map(|x| *x).collect::<Vec<_>>()).collect::<Vec<_>>();
        let this = unsafe { &*this };
        let r = this.create_server_config_builder(a_alpns);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_clone(this: *const iroh_endpoint_Endpoint) -> awiroh_Box<iroh_endpoint_Endpoint> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ConnectOptions_new() -> awiroh_Box<iroh_endpoint_ConnectOptions> {
    crate::rt::sync(|| {
        let r = iroh::endpoint::ConnectOptions::new();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ConnectOptions_with_transport_config(this: *mut iroh_endpoint_ConnectOptions, a_transport_config: *mut iroh_endpoint_QuicTransportConfig) -> awiroh_Box<iroh_endpoint_ConnectOptions> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_transport_config = unsafe { *Box::from_raw(a_transport_config) };
        let r = this.with_transport_config(a_transport_config);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ConnectOptions_with_additional_alpns(this: *mut iroh_endpoint_ConnectOptions, a_alpns: *const awiroh_Vec<awiroh_Vec<u8>>) -> awiroh_Box<iroh_endpoint_ConnectOptions> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_alpns = unsafe { (unsafe { &*a_alpns }).as_slice() }.iter().map(|x| unsafe { (x).as_slice() }.iter().map(|x| *x).collect::<Vec<_>>()).collect::<Vec<_>>();
        let r = this.with_additional_alpns(a_alpns);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ConnectOptions_default() -> awiroh_Box<iroh_endpoint_ConnectOptions> {
    crate::rt::sync(|| {
        let r = <iroh::endpoint::ConnectOptions as Default>::default();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ConnectOptions_clone(this: *const iroh_endpoint_ConnectOptions) -> awiroh_Box<iroh_endpoint_ConnectOptions> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_EndpointClosed_await(this: *mut iroh_endpoint_EndpointClosed, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        crate::rt::spawn(cb, user, async move {
            let r = this.await;
            let _ = r; awiroh_Unit::default()
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RelayStatus_url(this: *const iroh_endpoint_RelayStatus) -> awiroh_Box<iroh_RelayUrl> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.url();
        awiroh_Box::new(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RelayStatus_is_connected(this: *const iroh_endpoint_RelayStatus) -> bool {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.is_connected();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RelayStatus_last_error(this: *const iroh_endpoint_RelayStatus) -> awiroh_Option<awiroh_String> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.last_error();
        awiroh_Option::new(r.map(|x| awiroh_String::new((x.clone()).to_string())))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RelayStatus_auth_denied_reason(this: *const iroh_endpoint_RelayStatus) -> awiroh_Option<awiroh_String> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.auth_denied_reason();
        awiroh_Option::new(r.map(|x| awiroh_String::new(String::from(x))))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RelayStatus_is_protocol_incompatible(this: *const iroh_endpoint_RelayStatus) -> bool {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.is_protocol_incompatible();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RelayStatus_clone(this: *const iroh_endpoint_RelayStatus) -> awiroh_Box<iroh_endpoint_RelayStatus> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RelayStatus_eq(this: *const iroh_endpoint_RelayStatus, a_other: *mut iroh_endpoint_RelayStatus) -> bool {
    crate::rt::sync(|| {
        let a_other = std::mem::ManuallyDrop::new(awiroh_Box(a_other));
        let a_other = unsafe { (&*a_other).as_ref() }.clone();
        let this = unsafe { &*this };
        let r = PartialEq::eq(this, &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_protocol_Router_builder(a_endpoint: *mut iroh_endpoint_Endpoint) -> awiroh_Box<iroh_protocol_RouterBuilder> {
    crate::rt::sync(|| {
        let a_endpoint = unsafe { *Box::from_raw(a_endpoint) };
        let r = iroh::protocol::Router::builder(a_endpoint);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_protocol_Router_endpoint(this: *const iroh_protocol_Router) -> awiroh_Box<iroh_endpoint_Endpoint> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.endpoint();
        awiroh_Box::new(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_protocol_Router_is_shutdown(this: *const iroh_protocol_Router) -> bool {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.is_shutdown();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_protocol_Router_shutdown(this: *const iroh_protocol_Router, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = (&this).shutdown().await;
            awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| awiroh_String::new((e).to_string())))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_protocol_Router_clone(this: *const iroh_protocol_Router) -> awiroh_Box<iroh_protocol_Router> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_protocol_RouterBuilder_new(a_endpoint: *mut iroh_endpoint_Endpoint) -> awiroh_Box<iroh_protocol_RouterBuilder> {
    crate::rt::sync(|| {
        let a_endpoint = unsafe { *Box::from_raw(a_endpoint) };
        let r = iroh::protocol::RouterBuilder::new(a_endpoint);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_protocol_RouterBuilder_incoming_filter(this: *mut iroh_protocol_RouterBuilder, a_filter: *const crate::traits::awiroh_Closure_iroh_protocol_RouterBuilder_incoming_filter_filter_VTable) -> awiroh_Box<iroh_protocol_RouterBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_filter = crate::traits::awiroh_Closure_iroh_protocol_RouterBuilder_incoming_filter_filter(unsafe { *a_filter });
        let r = this.incoming_filter(std::sync::Arc::new(move |a0: &iroh::endpoint::Incoming| a_filter.call(a0)));
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_protocol_RouterBuilder_accept_ProtocolHandlerAdapter(this: *mut iroh_protocol_RouterBuilder, a_alpn_ptr: *const u8, a_alpn_len: usize, a_handler: *const crate::traits::iroh_protocol_ProtocolHandler_VTable) -> awiroh_Box<iroh_protocol_RouterBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_handler = crate::traits::iroh_protocol_ProtocolHandler_Adapter(unsafe { *a_handler });
        let a_alpn = unsafe { slice_from_raw(a_alpn_ptr, a_alpn_len) };
        let r = this.accept(a_alpn, Box::new(a_handler) as Box<dyn iroh::protocol::DynProtocolHandler>);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_protocol_RouterBuilder_accept_ClientHost(this: *mut iroh_protocol_RouterBuilder, a_alpn_ptr: *const u8, a_alpn_len: usize, a_handler: *mut iroh_services_ClientHost) -> awiroh_Box<iroh_protocol_RouterBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_handler = unsafe { *Box::from_raw(a_handler) };
        let a_alpn = unsafe { slice_from_raw(a_alpn_ptr, a_alpn_len) };
        let r = this.accept(a_alpn, Box::new(a_handler) as Box<dyn iroh::protocol::DynProtocolHandler>);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_protocol_RouterBuilder_endpoint(this: *const iroh_protocol_RouterBuilder) -> awiroh_Box<iroh_endpoint_Endpoint> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.endpoint();
        awiroh_Box::new(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_protocol_RouterBuilder_spawn(this: *mut iroh_protocol_RouterBuilder) -> awiroh_Box<iroh_protocol_Router> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.spawn();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_unstable_net_report_RelayLatencies_iter(this: *const iroh_unstable_net_report_RelayLatencies) -> awiroh_Vec<awiroh_Tuple3<iroh_unstable_net_report_Probe, awiroh_Box<iroh_RelayUrl>, std_time_Duration>> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.iter();
        awiroh_Vec::new(r.map(|x| { let (t0, t1, t2) = x; awiroh_Tuple3 { _0: iroh_unstable_net_report_Probe_to(t0), _1: awiroh_Box::new(t1.clone()), _2: duration_to_ffi(t2) } }).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_unstable_net_report_RelayLatencies_default() -> awiroh_Box<iroh_unstable_net_report_RelayLatencies> {
    crate::rt::sync(|| {
        let r = <iroh::unstable_net_report::RelayLatencies as Default>::default();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_unstable_net_report_RelayLatencies_eq(this: *const iroh_unstable_net_report_RelayLatencies, a_other: *mut iroh_unstable_net_report_RelayLatencies) -> bool {
    crate::rt::sync(|| {
        let a_other = std::mem::ManuallyDrop::new(awiroh_Box(a_other));
        let a_other = unsafe { (&*a_other).as_ref() }.clone();
        let this = unsafe { &*this };
        let r = PartialEq::eq(this, &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_unstable_net_report_RelayLatencies_clone(this: *const iroh_unstable_net_report_RelayLatencies) -> awiroh_Box<iroh_unstable_net_report_RelayLatencies> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_StaggeredError_to_string(this: *const iroh_dns_StaggeredError) -> awiroh_String {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_Builder_with_system_defaults(this: *mut iroh_dns_Builder) -> awiroh_Box<iroh_dns_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.with_system_defaults();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_Builder_with_nameserver(this: *mut iroh_dns_Builder, a_addr: std_net_SocketAddr, a_protocol: iroh_dns_DnsProtocol) -> awiroh_Box<iroh_dns_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_addr = socket_addr_from_ffi(&a_addr);
        let a_protocol = iroh_dns_DnsProtocol_from(&a_protocol);
        let r = this.with_nameserver(a_addr, a_protocol);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_Builder_with_nameservers(this: *mut iroh_dns_Builder, a_nameservers: *const awiroh_Vec<awiroh_Tuple2<std_net_SocketAddr, iroh_dns_DnsProtocol>>) -> awiroh_Box<iroh_dns_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_nameservers = unsafe { (unsafe { &*a_nameservers }).as_slice() }.iter().map(|x| (socket_addr_from_ffi(&x._0), iroh_dns_DnsProtocol_from(&x._1))).collect::<Vec<_>>();
        let r = this.with_nameservers(a_nameservers);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_Builder_add_nameserver_config(this: *mut iroh_dns_Builder, a_nameserver: *mut iroh_dns_NameserverConfig) -> awiroh_Box<iroh_dns_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_nameserver = unsafe { *Box::from_raw(a_nameserver) };
        let r = this.add_nameserver_config(a_nameserver);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_Builder_add_nameserver_configs(this: *mut iroh_dns_Builder, a_nameservers: *const awiroh_Vec<awiroh_Box<iroh_dns_NameserverConfig>>) -> awiroh_Box<iroh_dns_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_nameservers = unsafe { (unsafe { &*a_nameservers }).as_slice() }.iter().map(|x| unsafe { (x).as_ref() }.clone()).collect::<Vec<_>>();
        let r = this.add_nameserver_configs(a_nameservers);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_Builder_with_fallback_mode(this: *mut iroh_dns_Builder, a_mode: iroh_dns_FallbackMode) -> awiroh_Box<iroh_dns_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_mode = iroh_dns_FallbackMode_from(&a_mode);
        let r = this.with_fallback_mode(a_mode);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_Builder_disable_fallback(this: *mut iroh_dns_Builder) -> awiroh_Box<iroh_dns_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.disable_fallback();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_Builder_fallback_nameserver_configs(this: *mut iroh_dns_Builder, a_nameservers: *const awiroh_Vec<awiroh_Box<iroh_dns_NameserverConfig>>) -> awiroh_Box<iroh_dns_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_nameservers = unsafe { (unsafe { &*a_nameservers }).as_slice() }.iter().map(|x| unsafe { (x).as_ref() }.clone()).collect::<Vec<_>>();
        let r = this.fallback_nameserver_configs(a_nameservers);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_Builder_build(this: *mut iroh_dns_Builder) -> awiroh_Box<iroh_dns_DnsResolver> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.build();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_Builder_clone(this: *const iroh_dns_Builder) -> awiroh_Box<iroh_dns_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_Builder_default() -> awiroh_Box<iroh_dns_Builder> {
    crate::rt::sync(|| {
        let r = <iroh::dns::Builder as Default>::default();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_NameserverConfig_udp(a_addr: std_net_IpAddr) -> awiroh_Box<iroh_dns_NameserverConfig> {
    crate::rt::sync(|| {
        let a_addr = ip_addr_from_ffi(&a_addr);
        let r = iroh::dns::NameserverConfig::udp(a_addr);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_NameserverConfig_tcp(a_addr: std_net_IpAddr) -> awiroh_Box<iroh_dns_NameserverConfig> {
    crate::rt::sync(|| {
        let a_addr = ip_addr_from_ffi(&a_addr);
        let r = iroh::dns::NameserverConfig::tcp(a_addr);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_NameserverConfig_tls(a_addr: std_net_IpAddr) -> awiroh_Box<iroh_dns_NameserverConfig> {
    crate::rt::sync(|| {
        let a_addr = ip_addr_from_ffi(&a_addr);
        let r = iroh::dns::NameserverConfig::tls(a_addr);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_NameserverConfig_https(a_addr: std_net_IpAddr) -> awiroh_Box<iroh_dns_NameserverConfig> {
    crate::rt::sync(|| {
        let a_addr = ip_addr_from_ffi(&a_addr);
        let r = iroh::dns::NameserverConfig::https(a_addr);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_NameserverConfig_with_port(this: *mut iroh_dns_NameserverConfig, a_port: u16) -> awiroh_Box<iroh_dns_NameserverConfig> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_port = *&a_port;
        let r = this.with_port(a_port);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_NameserverConfig_with_tls_server_name(this: *mut iroh_dns_NameserverConfig, a_server_name: *const awiroh_String) -> awiroh_Box<iroh_dns_NameserverConfig> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_server_name = unsafe { (unsafe { &*a_server_name }).as_str() }.to_owned();
        let r = this.with_tls_server_name(a_server_name);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_NameserverConfig_clone(this: *const iroh_dns_NameserverConfig) -> awiroh_Box<iroh_dns_NameserverConfig> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_NameserverConfig_eq(this: *const iroh_dns_NameserverConfig, a_other: *mut iroh_dns_NameserverConfig) -> bool {
    crate::rt::sync(|| {
        let a_other = std::mem::ManuallyDrop::new(awiroh_Box(a_other));
        let a_other = unsafe { (&*a_other).as_ref() }.clone();
        let this = unsafe { &*this };
        let r = PartialEq::eq(this, &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsResolver_new() -> awiroh_Box<iroh_dns_DnsResolver> {
    crate::rt::sync(|| {
        let r = iroh::dns::DnsResolver::new();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsResolver_with_nameserver(a_nameserver: std_net_SocketAddr) -> awiroh_Box<iroh_dns_DnsResolver> {
    crate::rt::sync(|| {
        let a_nameserver = socket_addr_from_ffi(&a_nameserver);
        let r = iroh::dns::DnsResolver::with_nameserver(a_nameserver);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsResolver_builder() -> awiroh_Box<iroh_dns_Builder> {
    crate::rt::sync(|| {
        let r = iroh::dns::DnsResolver::builder();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsResolver_custom_ResolverAdapter(a_resolver: *const crate::traits::iroh_dns_Resolver_VTable) -> awiroh_Box<iroh_dns_DnsResolver> {
    crate::rt::sync(|| {
        let a_resolver = crate::traits::iroh_dns_Resolver_Adapter(unsafe { *a_resolver });
        let r = iroh::dns::DnsResolver::custom(a_resolver);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsResolver_clear_cache(this: *const iroh_dns_DnsResolver) {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        this.clear_cache();
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsResolver_reset(this: *const iroh_dns_DnsResolver) {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        this.reset();
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsResolver_lookup_txt(this: *const iroh_dns_DnsResolver, a_host: *const awiroh_String, a_timeout: std_time_Duration, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_host = unsafe { (unsafe { &*a_host }).as_str() }.to_owned();
        let a_timeout = duration_from_ffi(&a_timeout);
        crate::rt::spawn(cb, user, async move {
            let r = (&this).lookup_txt(a_host.as_str(), a_timeout).await;
            awiroh_Result::new(r.map(|v| awiroh_Vec::new(v.map(|x| awiroh_Box::new(x)).collect())).map_err(|e| iroh_dns_DnsError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsResolver_lookup_ipv4(this: *const iroh_dns_DnsResolver, a_host: *const awiroh_String, a_timeout: std_time_Duration, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_host = unsafe { (unsafe { &*a_host }).as_str() }.to_owned();
        let a_timeout = duration_from_ffi(&a_timeout);
        crate::rt::spawn(cb, user, async move {
            let r = (&this).lookup_ipv4(a_host.as_str(), a_timeout).await;
            awiroh_Result::new(r.map(|v| awiroh_Vec::new(v.map(|x| ip_addr_to_ffi(x)).collect())).map_err(|e| iroh_dns_DnsError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsResolver_lookup_ipv6(this: *const iroh_dns_DnsResolver, a_host: *const awiroh_String, a_timeout: std_time_Duration, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_host = unsafe { (unsafe { &*a_host }).as_str() }.to_owned();
        let a_timeout = duration_from_ffi(&a_timeout);
        crate::rt::spawn(cb, user, async move {
            let r = (&this).lookup_ipv6(a_host.as_str(), a_timeout).await;
            awiroh_Result::new(r.map(|v| awiroh_Vec::new(v.map(|x| ip_addr_to_ffi(x)).collect())).map_err(|e| iroh_dns_DnsError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsResolver_lookup_ipv4_ipv6(this: *const iroh_dns_DnsResolver, a_host: *const awiroh_String, a_timeout: std_time_Duration, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_host = unsafe { (unsafe { &*a_host }).as_str() }.to_owned();
        let a_timeout = duration_from_ffi(&a_timeout);
        crate::rt::spawn(cb, user, async move {
            let r = (&this).lookup_ipv4_ipv6(a_host.as_str(), a_timeout).await;
            awiroh_Result::new(r.map(|v| awiroh_Vec::new(v.map(|x| ip_addr_to_ffi(x)).collect())).map_err(|e| iroh_dns_DnsError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsResolver_resolve_host(this: *const iroh_dns_DnsResolver, a_url: *const awiroh_String, a_prefer_ipv6: bool, a_timeout: std_time_Duration, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_url = url::Url::parse(unsafe { (unsafe { &*a_url }).as_str() }).expect("invalid URL");
        let a_prefer_ipv6 = *&a_prefer_ipv6;
        let a_timeout = duration_from_ffi(&a_timeout);
        crate::rt::spawn(cb, user, async move {
            let r = (&this).resolve_host(&a_url, a_prefer_ipv6, a_timeout).await;
            awiroh_Result::new(r.map(|v| ip_addr_to_ffi(v)).map_err(|e| iroh_dns_DnsError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsResolver_resolve_host_all(this: *const iroh_dns_DnsResolver, a_url: *const awiroh_String, a_timeout: std_time_Duration) -> awiroh_Box<crate::traits::awiroh_RStream_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError> {
    crate::rt::sync(|| {
        let a_url = url::Url::parse(unsafe { (unsafe { &*a_url }).as_str() }).expect("invalid URL");
        let a_timeout = duration_from_ffi(&a_timeout);
        let this = unsafe { &*this };
        let r = this.resolve_host_all(&a_url, a_timeout);
        awiroh_Box::new(crate::traits::awiroh_RStream_awiroh_Result_std_net_IpAddr_iroh_dns_DnsError(Box::pin(r)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsResolver_lookup_ipv4_staggered(this: *const iroh_dns_DnsResolver, a_host: *const awiroh_String, a_timeout: std_time_Duration, a_delays_ms: *const awiroh_Vec<u64>, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_host = unsafe { (unsafe { &*a_host }).as_str() }.to_owned();
        let a_timeout = duration_from_ffi(&a_timeout);
        let a_delays_ms = unsafe { (unsafe { &*a_delays_ms }).as_slice() }.iter().map(|x| *x).collect::<Vec<_>>();
        crate::rt::spawn(cb, user, async move {
            let r = (&this).lookup_ipv4_staggered(a_host.as_str(), a_timeout, &a_delays_ms).await;
            awiroh_Result::new(r.map(|v| awiroh_Vec::new(v.map(|x| ip_addr_to_ffi(x)).collect())).map_err(|e| awiroh_Box::new(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsResolver_lookup_ipv6_staggered(this: *const iroh_dns_DnsResolver, a_host: *const awiroh_String, a_timeout: std_time_Duration, a_delays_ms: *const awiroh_Vec<u64>, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_host = unsafe { (unsafe { &*a_host }).as_str() }.to_owned();
        let a_timeout = duration_from_ffi(&a_timeout);
        let a_delays_ms = unsafe { (unsafe { &*a_delays_ms }).as_slice() }.iter().map(|x| *x).collect::<Vec<_>>();
        crate::rt::spawn(cb, user, async move {
            let r = (&this).lookup_ipv6_staggered(a_host.as_str(), a_timeout, &a_delays_ms).await;
            awiroh_Result::new(r.map(|v| awiroh_Vec::new(v.map(|x| ip_addr_to_ffi(x)).collect())).map_err(|e| awiroh_Box::new(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsResolver_lookup_ipv4_ipv6_staggered(this: *const iroh_dns_DnsResolver, a_host: *const awiroh_String, a_timeout: std_time_Duration, a_delays_ms: *const awiroh_Vec<u64>, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_host = unsafe { (unsafe { &*a_host }).as_str() }.to_owned();
        let a_timeout = duration_from_ffi(&a_timeout);
        let a_delays_ms = unsafe { (unsafe { &*a_delays_ms }).as_slice() }.iter().map(|x| *x).collect::<Vec<_>>();
        crate::rt::spawn(cb, user, async move {
            let r = (&this).lookup_ipv4_ipv6_staggered(a_host.as_str(), a_timeout, &a_delays_ms).await;
            awiroh_Result::new(r.map(|v| awiroh_Vec::new(v.map(|x| ip_addr_to_ffi(x)).collect())).map_err(|e| awiroh_Box::new(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsResolver_lookup_endpoint_by_id(this: *const iroh_dns_DnsResolver, a_endpoint_id: iroh_PublicKey, a_origin: *const awiroh_String, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_endpoint_id = iroh_PublicKey_from(&a_endpoint_id);
        let a_origin = unsafe { (unsafe { &*a_origin }).as_str() }.to_owned();
        crate::rt::spawn(cb, user, async move {
            let r = (&this).lookup_endpoint_by_id(&a_endpoint_id, a_origin.as_str()).await;
            awiroh_Result::new(r.map(|v| iroh_endpoint_info_EndpointInfo_to(v)).map_err(|e| iroh_dns_LookupError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsResolver_lookup_endpoint_by_domain_name(this: *const iroh_dns_DnsResolver, a_name: *const awiroh_String, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_name = unsafe { (unsafe { &*a_name }).as_str() }.to_owned();
        crate::rt::spawn(cb, user, async move {
            let r = (&this).lookup_endpoint_by_domain_name(a_name.as_str()).await;
            awiroh_Result::new(r.map(|v| iroh_endpoint_info_EndpointInfo_to(v)).map_err(|e| iroh_dns_LookupError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsResolver_clone(this: *const iroh_dns_DnsResolver) -> awiroh_Box<iroh_dns_DnsResolver> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsResolver_default() -> awiroh_Box<iroh_dns_DnsResolver> {
    crate::rt::sync(|| {
        let r = <iroh::dns::DnsResolver as Default>::default();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_TxtRecordData_iter(this: *const iroh_dns_TxtRecordData) -> awiroh_Vec<awiroh_Vec<u8>> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.iter();
        awiroh_Vec::new(r.map(|x| awiroh_Vec::new((x.to_vec()).into_iter().map(|x| x).collect())).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_TxtRecordData_clone(this: *const iroh_dns_TxtRecordData) -> awiroh_Box<iroh_dns_TxtRecordData> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_TxtRecordData_to_string(this: *const iroh_dns_TxtRecordData) -> awiroh_String {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_TxtRecordData_from_0(a_value: *const awiroh_Vec<awiroh_Vec<u8>>) -> awiroh_Box<iroh_dns_TxtRecordData> {
    crate::rt::sync(|| {
        let a_value = unsafe { (unsafe { &*a_value }).as_slice() }.iter().map(|x| unsafe { (x).as_slice() }.iter().map(|x| *x).collect::<Box<[_]>>()).collect::<Vec<_>>();
        let r = <iroh::dns::TxtRecordData as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_TxtRecordData_from_1(a_value: *const awiroh_Vec<awiroh_String>) -> awiroh_Box<iroh_dns_TxtRecordData> {
    crate::rt::sync(|| {
        let a_value = unsafe { (unsafe { &*a_value }).as_slice() }.iter().map(|x| unsafe { (x).as_str() }.to_owned()).collect::<Vec<_>>();
        let r = <iroh::dns::TxtRecordData as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_SecretKey_public(this: *const iroh_SecretKey) -> iroh_PublicKey {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.public();
        iroh_PublicKey_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_SecretKey_generate() -> awiroh_Box<iroh_SecretKey> {
    crate::rt::sync(|| {
        let r = iroh::SecretKey::generate();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_SecretKey_sign(this: *const iroh_SecretKey, a_msg_ptr: *const u8, a_msg_len: usize) -> iroh_Signature {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let a_msg = unsafe { slice_from_raw(a_msg_ptr, a_msg_len) };
        let r = this.sign(a_msg);
        iroh_Signature_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_SecretKey_to_bytes(this: *const iroh_SecretKey) -> awiroh_Vec<u8> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.to_bytes();
        awiroh_Vec::new(r.to_vec())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_SecretKey_from_bytes(a_bytes_ptr: *const u8) -> awiroh_Box<iroh_SecretKey> {
    crate::rt::sync(|| {
        let a_bytes = unsafe { *(a_bytes_ptr as *const [u8; 32]) };
        let r = iroh::SecretKey::from_bytes(&a_bytes);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_SecretKey_clone(this: *const iroh_SecretKey) -> awiroh_Box<iroh_SecretKey> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_SecretKey_from_str(a_s: *const awiroh_String) -> awiroh_Result<awiroh_Box<iroh_SecretKey>, iroh_KeyParsingError> {
    crate::rt::sync(|| {
        let a_s = unsafe { (unsafe { &*a_s }).as_str() }.to_owned();
        let r = <iroh::SecretKey as std::str::FromStr>::from_str(a_s.as_str());
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_KeyParsingError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_SecretKey_from_0(a_value_ptr: *const u8) -> awiroh_Box<iroh_SecretKey> {
    crate::rt::sync(|| {
        let a_value = unsafe { *(a_value_ptr as *const [u8; 32]) };
        let r = <iroh::SecretKey as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_SecretKey_from_1(a_value_ptr: *const u8) -> awiroh_Box<iroh_SecretKey> {
    crate::rt::sync(|| {
        let a_value = unsafe { *(a_value_ptr as *const [u8; 32]) };
        let r = <iroh::SecretKey as From<_>>::from(&a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_SecretKey_try_from_0(a_value_ptr: *const u8, a_value_len: usize) -> awiroh_Result<awiroh_Box<iroh_SecretKey>, iroh_KeyParsingError> {
    crate::rt::sync(|| {
        let a_value = unsafe { slice_from_raw(a_value_ptr, a_value_len) };
        let r = <iroh::SecretKey as TryFrom<_>>::try_from(a_value);
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_KeyParsingError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayUrl_signature_canonical(this: *const iroh_RelayUrl) -> awiroh_Option<awiroh_String> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.signature_canonical();
        awiroh_Option::new((r).map(|x| awiroh_String::new(String::from(x))))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayUrl_clone(this: *const iroh_RelayUrl) -> awiroh_Box<iroh_RelayUrl> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayUrl_to_string(this: *const iroh_RelayUrl) -> awiroh_String {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayUrl_eq(this: *const iroh_RelayUrl, a_other: *mut iroh_RelayUrl) -> bool {
    crate::rt::sync(|| {
        let a_other = std::mem::ManuallyDrop::new(awiroh_Box(a_other));
        let a_other = unsafe { (&*a_other).as_ref() }.clone();
        let this = unsafe { &*this };
        let r = PartialEq::eq(this, &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayUrl_cmp(this: *const iroh_RelayUrl, a_other: *mut iroh_RelayUrl) -> i8 {
    crate::rt::sync(|| {
        let a_other = std::mem::ManuallyDrop::new(awiroh_Box(a_other));
        let a_other = unsafe { (&*a_other).as_ref() }.clone();
        let this = unsafe { &*this };
        let r = (Ord::cmp(this, &a_other) as i8);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayUrl_hash(this: *const iroh_RelayUrl) -> u64 {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = { use std::hash::{Hash, Hasher}; let mut h = std::collections::hash_map::DefaultHasher::new(); this.hash(&mut h); h.finish() };
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayUrl_from_0(a_value: *const awiroh_String) -> awiroh_Box<iroh_RelayUrl> {
    crate::rt::sync(|| {
        let a_value = url::Url::parse(unsafe { (unsafe { &*a_value }).as_str() }).expect("invalid URL");
        let r = <iroh::RelayUrl as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayUrl_from_str(a_s: *const awiroh_String) -> awiroh_Result<awiroh_Box<iroh_RelayUrl>, awiroh_Box<iroh_RelayUrlParseError>> {
    crate::rt::sync(|| {
        let a_s = unsafe { (unsafe { &*a_s }).as_str() }.to_owned();
        let r = <iroh::RelayUrl as std::str::FromStr>::from_str(a_s.as_str());
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayUrl_from_1(a_value: *mut iroh_RelayUrl) -> awiroh_Box<iroh_RelayUrl> {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::RelayUrl as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayUrlParseError_from_0(a_value: *mut iroh_RelayUrlParseError) -> awiroh_Box<iroh_RelayUrlParseError> {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::RelayUrlParseError as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayUrlParseError_to_string(this: *const iroh_RelayUrlParseError) -> awiroh_String {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_SignatureError_new() -> awiroh_Box<iroh_SignatureError> {
    crate::rt::sync(|| {
        let r = iroh::SignatureError::new();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_SignatureError_from_0(a_value: *mut iroh_SignatureError) -> awiroh_Box<iroh_SignatureError> {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::SignatureError as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_SignatureError_to_string(this: *const iroh_SignatureError) -> awiroh_String {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayMap_empty() -> awiroh_Box<iroh_RelayMap> {
    crate::rt::sync(|| {
        let r = iroh::RelayMap::empty();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayMap_try_from_iter(a_urls: *const awiroh_Vec<awiroh_String>) -> awiroh_Result<awiroh_Box<iroh_RelayMap>, awiroh_Box<iroh_RelayUrlParseError>> {
    crate::rt::sync(|| {
        let a_urls = unsafe { (unsafe { &*a_urls }).as_slice() }.iter().map(|x| unsafe { (x).as_str() }.to_owned()).collect::<Vec<_>>();
        let r = iroh::RelayMap::try_from_iter(a_urls.iter().map(|x| x.as_str()));
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayMap_contains(this: *const iroh_RelayMap, a_url: *const iroh_RelayUrl) -> bool {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let a_url = unsafe { &*a_url };
        let r = this.contains(a_url);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayMap_get(this: *const iroh_RelayMap, a_url: *const iroh_RelayUrl) -> awiroh_Option<iroh_RelayConfig> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let a_url = unsafe { &*a_url };
        let r = this.get(a_url);
        awiroh_Option::new((r).map(|x| iroh_RelayConfig_to((*x).clone())))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayMap_len(this: *const iroh_RelayMap) -> usize {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.len();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayMap_is_empty(this: *const iroh_RelayMap) -> bool {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.is_empty();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayMap_remove(this: *const iroh_RelayMap, a_url: *const iroh_RelayUrl) -> awiroh_Option<iroh_RelayConfig> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let a_url = unsafe { &*a_url };
        let r = this.remove(a_url);
        awiroh_Option::new((r).map(|x| iroh_RelayConfig_to((*x).clone())))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayMap_extend(this: *const iroh_RelayMap, a_other: *const iroh_RelayMap) {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let a_other = unsafe { &*a_other };
        this.extend(a_other);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayMap_with_auth_token(this: *mut iroh_RelayMap, a_auth_token: *const awiroh_String) -> awiroh_Box<iroh_RelayMap> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_auth_token = unsafe { (unsafe { &*a_auth_token }).as_str() }.to_owned();
        let r = this.with_auth_token(a_auth_token);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayMap_clone(this: *const iroh_RelayMap) -> awiroh_Box<iroh_RelayMap> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayMap_eq(this: *const iroh_RelayMap, a_other: *mut iroh_RelayMap) -> bool {
    crate::rt::sync(|| {
        let a_other = std::mem::ManuallyDrop::new(awiroh_Box(a_other));
        let a_other = unsafe { (&*a_other).as_ref() }.clone();
        let this = unsafe { &*this };
        let r = PartialEq::eq(this, &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayMap_from_0(a_value: *mut iroh_RelayUrl) -> awiroh_Box<iroh_RelayMap> {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::RelayMap as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayMap_to_string(this: *const iroh_RelayMap) -> awiroh_String {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_CustomAddr_from_parts(a_id: u64, a_data_ptr: *const u8, a_data_len: usize) -> awiroh_Box<iroh_CustomAddr> {
    crate::rt::sync(|| {
        let a_id = *&a_id;
        let a_data = unsafe { slice_from_raw(a_data_ptr, a_data_len) };
        let r = iroh_base::CustomAddr::from_parts(a_id, a_data);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_CustomAddr_id(this: *const iroh_CustomAddr) -> u64 {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.id();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_CustomAddr_data(this: *const iroh_CustomAddr) -> awiroh_Vec<u8> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.data();
        awiroh_Vec::new((r.to_vec()).into_iter().map(|x| x).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_CustomAddr_to_vec(this: *const iroh_CustomAddr) -> awiroh_Vec<u8> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.to_vec();
        awiroh_Vec::new((r).into_iter().map(|x| x).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_CustomAddr_from_bytes(a_data_ptr: *const u8, a_data_len: usize) -> awiroh_Result<awiroh_Box<iroh_CustomAddr>, awiroh_String> {
    crate::rt::sync(|| {
        let a_data = unsafe { slice_from_raw(a_data_ptr, a_data_len) };
        let r = iroh_base::CustomAddr::from_bytes(a_data);
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| awiroh_String::new(String::from(e))))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_CustomAddr_clone(this: *const iroh_CustomAddr) -> awiroh_Box<iroh_CustomAddr> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_CustomAddr_eq(this: *const iroh_CustomAddr, a_other: *mut iroh_CustomAddr) -> bool {
    crate::rt::sync(|| {
        let a_other = std::mem::ManuallyDrop::new(awiroh_Box(a_other));
        let a_other = unsafe { (&*a_other).as_ref() }.clone();
        let this = unsafe { &*this };
        let r = PartialEq::eq(this, &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_CustomAddr_cmp(this: *const iroh_CustomAddr, a_other: *mut iroh_CustomAddr) -> i8 {
    crate::rt::sync(|| {
        let a_other = std::mem::ManuallyDrop::new(awiroh_Box(a_other));
        let a_other = unsafe { (&*a_other).as_ref() }.clone();
        let this = unsafe { &*this };
        let r = (Ord::cmp(this, &a_other) as i8);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_CustomAddr_hash(this: *const iroh_CustomAddr) -> u64 {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = { use std::hash::{Hash, Hasher}; let mut h = std::collections::hash_map::DefaultHasher::new(); this.hash(&mut h); h.finish() };
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_CustomAddr_to_string(this: *const iroh_CustomAddr) -> awiroh_String {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_api_secret_ApiSecret_new(a_secret: *mut iroh_SecretKey, a_remote: *const iroh_EndpointAddr) -> awiroh_Box<iroh_services_api_secret_ApiSecret> {
    crate::rt::sync(|| {
        let a_secret = unsafe { *Box::from_raw(a_secret) };
        let a_remote = iroh_EndpointAddr_from(unsafe { &*a_remote });
        let r = iroh_services::api_secret::ApiSecret::new(a_secret, a_remote);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_api_secret_ApiSecret_from_env_var(a_env_var: *const awiroh_String) -> awiroh_Result<awiroh_Box<iroh_services_api_secret_ApiSecret>, iroh_services_api_secret_FromEnvError> {
    crate::rt::sync(|| {
        let a_env_var = unsafe { (unsafe { &*a_env_var }).as_str() }.to_owned();
        let r = iroh_services::api_secret::ApiSecret::from_env_var(a_env_var.as_str());
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_services_api_secret_FromEnvError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_api_secret_ApiSecret_addr(this: *const iroh_services_api_secret_ApiSecret) -> iroh_EndpointAddr {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.addr();
        iroh_EndpointAddr_to(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_api_secret_ApiSecret_clone(this: *const iroh_services_api_secret_ApiSecret) -> awiroh_Box<iroh_services_api_secret_ApiSecret> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_api_secret_ApiSecret_to_string(this: *const iroh_services_api_secret_ApiSecret) -> awiroh_String {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_api_secret_ApiSecret_from_str(a_s: *const awiroh_String) -> awiroh_Result<awiroh_Box<iroh_services_api_secret_ApiSecret>, awiroh_String> {
    crate::rt::sync(|| {
        let a_s = unsafe { (unsafe { &*a_s }).as_str() }.to_owned();
        let r = <iroh_services::api_secret::ApiSecret as std::str::FromStr>::from_str(a_s.as_str());
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| awiroh_String::new((e).to_string())))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_caps_Caps_client() -> awiroh_Box<iroh_services_caps_Caps> {
    crate::rt::sync(|| {
        let r = iroh_services::caps::Caps::client();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_caps_Caps_relay_use() -> awiroh_Box<iroh_services_caps_Caps> {
    crate::rt::sync(|| {
        let r = iroh_services::caps::Caps::relay_use();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_caps_Caps_net_diagnostics_get_any() -> awiroh_Box<iroh_services_caps_Caps> {
    crate::rt::sync(|| {
        let r = iroh_services::caps::Caps::net_diagnostics_get_any();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_caps_Caps_eq(this: *const iroh_services_caps_Caps, a_other: *mut iroh_services_caps_Caps) -> bool {
    crate::rt::sync(|| {
        let a_other = std::mem::ManuallyDrop::new(awiroh_Box(a_other));
        let a_other = unsafe { (&*a_other).as_ref() }.clone();
        let this = unsafe { &*this };
        let r = PartialEq::eq(this, &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_caps_Caps_clone(this: *const iroh_services_caps_Caps) -> awiroh_Box<iroh_services_caps_Caps> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_caps_OpenSshKeyError_new(a_reason: *const awiroh_String) -> awiroh_Box<iroh_services_caps_OpenSshKeyError> {
    crate::rt::sync(|| {
        let a_reason = unsafe { (unsafe { &*a_reason }).as_str() }.to_owned();
        let r = iroh_services::caps::OpenSshKeyError::new(Box::leak(a_reason.into_boxed_str()));
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_caps_OpenSshKeyError_from_0(a_value: *mut iroh_services_caps_OpenSshKeyError) -> awiroh_Box<iroh_services_caps_OpenSshKeyError> {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh_services::caps::OpenSshKeyError as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_caps_OpenSshKeyError_from_1(a_value: *mut iroh_services_caps_OpenSshKeyError) -> awiroh_Box<iroh_services_caps_OpenSshKeyError> {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh_services::caps::OpenSshKeyError as From<_>>::from(a_value);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_caps_OpenSshKeyError_to_string(this: *const iroh_services_caps_OpenSshKeyError) -> awiroh_String {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_ClientHost_new(a_endpoint: *const iroh_endpoint_Endpoint) -> awiroh_Box<iroh_services_ClientHost> {
    crate::rt::sync(|| {
        let a_endpoint = unsafe { &*a_endpoint };
        let r = iroh_services::ClientHost::new(a_endpoint);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_ApiToken_encode(this: *const iroh_services_ApiToken) -> awiroh_Vec<u8> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.encode();
        awiroh_Vec::new((r).into_iter().map(|x| x).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_ApiToken_clone(this: *const iroh_services_ApiToken) -> awiroh_Box<iroh_services_ApiToken> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_ApiToken_eq(this: *const iroh_services_ApiToken, a_other: *mut iroh_services_ApiToken) -> bool {
    crate::rt::sync(|| {
        let a_other = std::mem::ManuallyDrop::new(awiroh_Box(a_other));
        let a_other = unsafe { (&*a_other).as_ref() }.clone();
        let this = unsafe { &*this };
        let r = PartialEq::eq(this, &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_Client_builder(a_endpoint: *const iroh_endpoint_Endpoint) -> awiroh_Box<iroh_services_ClientBuilder> {
    crate::rt::sync(|| {
        let a_endpoint = unsafe { &*a_endpoint };
        let r = iroh_services::Client::builder(a_endpoint);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_Client_name(this: *const iroh_services_Client, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = (&this).name().await;
            awiroh_Result::new(r.map(|v| awiroh_Option::new((v).map(|x| awiroh_String::new(String::from(x))))).map_err(|e| iroh_services_Error_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_Client_group(this: *const iroh_services_Client, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = (&this).group().await;
            awiroh_Result::new(r.map(|v| awiroh_Option::new((v).map(|x| awiroh_String::new(String::from(x))))).map_err(|e| iroh_services_Error_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_Client_set_name(this: *const iroh_services_Client, a_name: *const awiroh_String, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_name = unsafe { (unsafe { &*a_name }).as_str() }.to_owned();
        crate::rt::spawn(cb, user, async move {
            let r = (&this).set_name(a_name).await;
            awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| iroh_services_Error_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_Client_set_group(this: *const iroh_services_Client, a_group: *const awiroh_String, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_group = unsafe { (unsafe { &*a_group }).as_str() }.to_owned();
        crate::rt::spawn(cb, user, async move {
            let r = (&this).set_group(a_group).await;
            awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| iroh_services_Error_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_Client_set_attributes(this: *const iroh_services_Client, a_attrs: *const awiroh_Vec<awiroh_Tuple2<awiroh_String, awiroh_String>>, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_attrs = unsafe { (unsafe { &*a_attrs }).as_slice() }.iter().map(|x| (unsafe { (&x._0).as_str() }.to_owned(), unsafe { (&x._1).as_str() }.to_owned())).collect::<Vec<_>>();
        crate::rt::spawn(cb, user, async move {
            let r = (&this).set_attributes(a_attrs).await;
            awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| iroh_services_Error_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_Client_set_attribute(this: *const iroh_services_Client, a_key: *const awiroh_String, a_value: *const awiroh_String, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_key = unsafe { (unsafe { &*a_key }).as_str() }.to_owned();
        let a_value = unsafe { (unsafe { &*a_value }).as_str() }.to_owned();
        crate::rt::spawn(cb, user, async move {
            let r = (&this).set_attribute(a_key, a_value).await;
            awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| iroh_services_Error_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_Client_ping(this: *const iroh_services_Client, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = (&this).ping().await;
            awiroh_Result::new(r.map(|v| iroh_services_Pong_to(&v)).map_err(|e| iroh_services_Error_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_Client_push_metrics(this: *const iroh_services_Client, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = (&this).push_metrics().await;
            awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| iroh_services_Error_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_Client_shutdown(this: *const iroh_services_Client, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = (&this).shutdown().await;
            let _ = r; awiroh_Unit::default()
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_Client_grant_capability(this: *const iroh_services_Client, a_remote_id: iroh_PublicKey, a_caps: *mut iroh_services_caps_Caps, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_remote_id = iroh_PublicKey_from(&a_remote_id);
        let a_caps = unsafe { *Box::from_raw(a_caps) };
        crate::rt::spawn(cb, user, async move {
            let r = (&this).grant_capability(a_remote_id, a_caps).await;
            awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| iroh_services_Error_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_Client_net_diagnostics(this: *const iroh_services_Client, a_send: bool, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { (*this).clone() };
        let a_send = *&a_send;
        crate::rt::spawn(cb, user, async move {
            let r = (&this).net_diagnostics(a_send).await;
            awiroh_Result::new(r.map(|v| iroh_services_net_diagnostics_DiagnosticsReport_to(v)).map_err(|e| iroh_services_Error_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_Client_clone(this: *const iroh_services_Client) -> awiroh_Box<iroh_services_Client> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_ClientBuilder_new(a_endpoint: *const iroh_endpoint_Endpoint) -> awiroh_Box<iroh_services_ClientBuilder> {
    crate::rt::sync(|| {
        let a_endpoint = unsafe { &*a_endpoint };
        let r = iroh_services::ClientBuilder::new(a_endpoint);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_ClientBuilder_metrics_interval(this: *mut iroh_services_ClientBuilder, a_interval: std_time_Duration) -> awiroh_Box<iroh_services_ClientBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_interval = duration_from_ffi(&a_interval);
        let r = this.metrics_interval(a_interval);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_ClientBuilder_disable_metrics_interval(this: *mut iroh_services_ClientBuilder) -> awiroh_Box<iroh_services_ClientBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.disable_metrics_interval();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_ClientBuilder_name(this: *mut iroh_services_ClientBuilder, a_name: *const awiroh_String) -> awiroh_Result<awiroh_Box<iroh_services_ClientBuilder>, iroh_services_BuildError> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_name = unsafe { (unsafe { &*a_name }).as_str() }.to_owned();
        let r = this.name(a_name);
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_services_BuildError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_ClientBuilder_group(this: *mut iroh_services_ClientBuilder, a_group: *const awiroh_String) -> awiroh_Result<awiroh_Box<iroh_services_ClientBuilder>, iroh_services_BuildError> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_group = unsafe { (unsafe { &*a_group }).as_str() }.to_owned();
        let r = this.group(a_group);
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_services_BuildError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_ClientBuilder_attributes(this: *mut iroh_services_ClientBuilder, a_attrs: *const awiroh_Vec<awiroh_Tuple2<awiroh_String, awiroh_String>>) -> awiroh_Result<awiroh_Box<iroh_services_ClientBuilder>, iroh_services_BuildError> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_attrs = unsafe { (unsafe { &*a_attrs }).as_slice() }.iter().map(|x| (unsafe { (&x._0).as_str() }.to_owned(), unsafe { (&x._1).as_str() }.to_owned())).collect::<Vec<_>>();
        let r = this.attributes(a_attrs);
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_services_BuildError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_ClientBuilder_api_secret_from_env(this: *mut iroh_services_ClientBuilder) -> awiroh_Result<awiroh_Box<iroh_services_ClientBuilder>, iroh_services_BuildError> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.api_secret_from_env();
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_services_BuildError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_ClientBuilder_api_secret_from_str(this: *mut iroh_services_ClientBuilder, a_secret_key: *const awiroh_String) -> awiroh_Result<awiroh_Box<iroh_services_ClientBuilder>, iroh_services_BuildError> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_secret_key = unsafe { (unsafe { &*a_secret_key }).as_str() }.to_owned();
        let r = this.api_secret_from_str(a_secret_key.as_str());
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_services_BuildError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_ClientBuilder_api_secret(this: *mut iroh_services_ClientBuilder, a_ticket: *mut iroh_services_api_secret_ApiSecret) -> awiroh_Box<iroh_services_ClientBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_ticket = unsafe { *Box::from_raw(a_ticket) };
        let r = this.api_secret(a_ticket);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_ClientBuilder_ssh_key(this: *mut iroh_services_ClientBuilder, a_pem: *const awiroh_String) -> awiroh_Result<awiroh_Box<iroh_services_ClientBuilder>, iroh_services_BuildError> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_pem = unsafe { (unsafe { &*a_pem }).as_str() }.to_owned();
        let r = this.ssh_key(a_pem.as_str());
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_services_BuildError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_ClientBuilder_remote(this: *mut iroh_services_ClientBuilder, a_remote: *const iroh_EndpointAddr) -> awiroh_Box<iroh_services_ClientBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_remote = iroh_EndpointAddr_from(unsafe { &*a_remote });
        let r = this.remote(a_remote);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_ClientBuilder_build(this: *mut iroh_services_ClientBuilder, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        crate::rt::spawn(cb, user, async move {
            let r = this.build().await;
            awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_services_BuildError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_IrohServicesPreset_builder() -> awiroh_Box<iroh_services_PresetBuilder> {
    crate::rt::sync(|| {
        let r = iroh_services::IrohServicesPreset::builder();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_IrohServicesPreset_api_secret(this: *const iroh_services_IrohServicesPreset) -> awiroh_Box<iroh_services_api_secret_ApiSecret> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.api_secret();
        awiroh_Box::new(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_IrohServicesPreset_client_builder(this: *const iroh_services_IrohServicesPreset, a_endpoint: *const iroh_endpoint_Endpoint) -> awiroh_Box<iroh_services_ClientBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let a_endpoint = unsafe { &*a_endpoint };
        let r = this.client_builder(a_endpoint);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_IrohServicesPreset_clone(this: *const iroh_services_IrohServicesPreset) -> awiroh_Box<iroh_services_IrohServicesPreset> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_IrohServicesPreset_Preset_apply(this: *mut iroh_services_IrohServicesPreset, a_builder: *mut iroh_endpoint_Builder) -> awiroh_Box<iroh_endpoint_Builder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_builder = unsafe { *Box::from_raw(a_builder) };
        let r = <iroh_services::IrohServicesPreset as iroh::endpoint::presets::Preset>::apply(this, a_builder);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_PresetBuilder_secret_key(this: *mut iroh_services_PresetBuilder, a_secret_key: *mut iroh_SecretKey) -> awiroh_Box<iroh_services_PresetBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_secret_key = unsafe { *Box::from_raw(a_secret_key) };
        let r = this.secret_key(a_secret_key);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_PresetBuilder_relays(this: *mut iroh_services_PresetBuilder, a_relays: *const awiroh_Vec<awiroh_String>) -> awiroh_Result<awiroh_Box<iroh_services_PresetBuilder>, iroh_services_PresetError> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_relays = unsafe { (unsafe { &*a_relays }).as_slice() }.iter().map(|x| unsafe { (x).as_str() }.to_owned()).collect::<Vec<_>>();
        let r = this.relays(a_relays);
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_services_PresetError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_PresetBuilder_relay_mode(this: *mut iroh_services_PresetBuilder, a_mode: *const iroh_endpoint_RelayMode) -> awiroh_Box<iroh_services_PresetBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_mode = iroh_endpoint_RelayMode_from(unsafe { &*a_mode });
        let r = this.relay_mode(a_mode);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_PresetBuilder_relay_map(this: *mut iroh_services_PresetBuilder, a_map: *mut iroh_RelayMap) -> awiroh_Box<iroh_services_PresetBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_map = unsafe { *Box::from_raw(a_map) };
        let r = this.relay_map(a_map);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_PresetBuilder_api_secret_from_env(this: *mut iroh_services_PresetBuilder) -> awiroh_Result<awiroh_Box<iroh_services_PresetBuilder>, iroh_services_PresetError> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.api_secret_from_env();
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_services_PresetError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_PresetBuilder_api_secret_from_str(this: *mut iroh_services_PresetBuilder, a_secret_key: *const awiroh_String) -> awiroh_Result<awiroh_Box<iroh_services_PresetBuilder>, iroh_services_PresetError> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_secret_key = unsafe { (unsafe { &*a_secret_key }).as_str() }.to_owned();
        let r = this.api_secret_from_str(a_secret_key.as_str());
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_services_PresetError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_PresetBuilder_api_secret(this: *mut iroh_services_PresetBuilder, a_api_secret: *mut iroh_services_api_secret_ApiSecret) -> awiroh_Box<iroh_services_PresetBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let a_api_secret = unsafe { *Box::from_raw(a_api_secret) };
        let r = this.api_secret(a_api_secret);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_PresetBuilder_build(this: *mut iroh_services_PresetBuilder) -> awiroh_Result<awiroh_Box<iroh_services_IrohServicesPreset>, iroh_services_PresetError> {
    crate::rt::sync(|| {
        let this = unsafe { *Box::from_raw(this) };
        let r = this.build();
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_services_PresetError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_PresetBuilder_clone(this: *const iroh_services_PresetBuilder) -> awiroh_Box<iroh_services_PresetBuilder> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_CubicConfig_initial_window(this: *mut iroh_endpoint_CubicConfig, a_value: u64) -> awiroh_Box<iroh_endpoint_CubicConfig> {
    crate::rt::sync(|| {
        let a_value = *&a_value;
        let this = unsafe { &mut *this };
        let r = this.initial_window(a_value);
        awiroh_Box::new(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_CubicConfig_clone(this: *const iroh_endpoint_CubicConfig) -> awiroh_Box<iroh_endpoint_CubicConfig> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_CubicConfig_default() -> awiroh_Box<iroh_endpoint_CubicConfig> {
    crate::rt::sync(|| {
        let r = <noq_proto::congestion::CubicConfig as Default>::default();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_CubicConfig_ControllerFactory_build(this: *mut iroh_endpoint_CubicConfig, a_now: std_time_Duration, a_current_mtu: u16) -> awiroh_Box<iroh_endpoint_DynController> {
    crate::rt::sync(|| {
        let this = std::sync::Arc::new(unsafe { (*this).clone() });
        let a_now = instant_from_ffi(&a_now);
        let a_current_mtu = *&a_current_mtu;
        let r = <noq_proto::congestion::CubicConfig as noq_proto::congestion::ControllerFactory>::build(this, a_now, a_current_mtu);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Cubic_new(a_config: *const iroh_endpoint_CubicConfig, a__now: std_time_Duration, a_current_mtu: u16) -> awiroh_Box<iroh_endpoint_Cubic> {
    crate::rt::sync(|| {
        let a_config = std::sync::Arc::new(unsafe { (*a_config).clone() });
        let a__now = instant_from_ffi(&a__now);
        let a_current_mtu = *&a_current_mtu;
        let r = noq_proto::congestion::Cubic::new(a_config, a__now, a_current_mtu);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Cubic_clone(this: *const iroh_endpoint_Cubic) -> awiroh_Box<iroh_endpoint_Cubic> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Cubic_Controller_on_sent(this: *mut iroh_endpoint_Cubic, a_now: std_time_Duration, a_bytes: u64, a_largest_pn: u64) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_bytes = *&a_bytes;
        let a_largest_pn = *&a_largest_pn;
        let this = unsafe { &mut *this };
        <noq_proto::congestion::Cubic as noq_proto::congestion::Controller>::on_sent(this, a_now, a_bytes, a_largest_pn);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Cubic_Controller_on_packet_sent(this: *mut iroh_endpoint_Cubic, a_now: std_time_Duration, a_bytes: u16, a_pn: u64) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_bytes = *&a_bytes;
        let a_pn = *&a_pn;
        let this = unsafe { &mut *this };
        <noq_proto::congestion::Cubic as noq_proto::congestion::Controller>::on_packet_sent(this, a_now, a_bytes, a_pn);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Cubic_Controller_on_cwnd_limited(this: *mut iroh_endpoint_Cubic) {
    crate::rt::sync(|| {
        let this = unsafe { &mut *this };
        <noq_proto::congestion::Cubic as noq_proto::congestion::Controller>::on_cwnd_limited(this);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Cubic_Controller_on_ack(this: *mut iroh_endpoint_Cubic, a_now: std_time_Duration, a_sent: std_time_Duration, a_bytes: u64, a_pn: u64, a_app_limited: bool, a_rtt: *const iroh_endpoint_RttEstimator) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_sent = instant_from_ffi(&a_sent);
        let a_bytes = *&a_bytes;
        let a_pn = *&a_pn;
        let a_app_limited = *&a_app_limited;
        let this = unsafe { &mut *this };
        let a_rtt = unsafe { &*a_rtt };
        <noq_proto::congestion::Cubic as noq_proto::congestion::Controller>::on_ack(this, a_now, a_sent, a_bytes, a_pn, a_app_limited, a_rtt);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Cubic_Controller_on_end_acks(this: *mut iroh_endpoint_Cubic, a_now: std_time_Duration, a_in_flight: u64, a_app_limited: bool, a_largest_packet_num_acked: awiroh_Option<u64>) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_in_flight = *&a_in_flight;
        let a_app_limited = *&a_app_limited;
        let a_largest_packet_num_acked = unsafe { (&a_largest_packet_num_acked).as_option() }.map(|x| *x);
        let this = unsafe { &mut *this };
        <noq_proto::congestion::Cubic as noq_proto::congestion::Controller>::on_end_acks(this, a_now, a_in_flight, a_app_limited, a_largest_packet_num_acked);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Cubic_Controller_on_congestion_event(this: *mut iroh_endpoint_Cubic, a_now: std_time_Duration, a_sent: std_time_Duration, a_is_persistent_congestion: bool, a_is_ecn: bool, a_lost_bytes: u64, a_largest_lost_pn: u64) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_sent = instant_from_ffi(&a_sent);
        let a_is_persistent_congestion = *&a_is_persistent_congestion;
        let a_is_ecn = *&a_is_ecn;
        let a_lost_bytes = *&a_lost_bytes;
        let a_largest_lost_pn = *&a_largest_lost_pn;
        let this = unsafe { &mut *this };
        <noq_proto::congestion::Cubic as noq_proto::congestion::Controller>::on_congestion_event(this, a_now, a_sent, a_is_persistent_congestion, a_is_ecn, a_lost_bytes, a_largest_lost_pn);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Cubic_Controller_on_packet_lost(this: *mut iroh_endpoint_Cubic, a_lost_bytes: u16, a_pn: u64, a_now: std_time_Duration) {
    crate::rt::sync(|| {
        let a_lost_bytes = *&a_lost_bytes;
        let a_pn = *&a_pn;
        let a_now = instant_from_ffi(&a_now);
        let this = unsafe { &mut *this };
        <noq_proto::congestion::Cubic as noq_proto::congestion::Controller>::on_packet_lost(this, a_lost_bytes, a_pn, a_now);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Cubic_Controller_on_spurious_congestion_event(this: *mut iroh_endpoint_Cubic) {
    crate::rt::sync(|| {
        let this = unsafe { &mut *this };
        <noq_proto::congestion::Cubic as noq_proto::congestion::Controller>::on_spurious_congestion_event(this);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Cubic_Controller_on_mtu_update(this: *mut iroh_endpoint_Cubic, a_new_mtu: u16) {
    crate::rt::sync(|| {
        let a_new_mtu = *&a_new_mtu;
        let this = unsafe { &mut *this };
        <noq_proto::congestion::Cubic as noq_proto::congestion::Controller>::on_mtu_update(this, a_new_mtu);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Cubic_Controller_on_ack_frequency_update(this: *mut iroh_endpoint_Cubic, a_ack_eliciting_threshold: u64, a_requested_max_ack_delay: std_time_Duration) {
    crate::rt::sync(|| {
        let a_ack_eliciting_threshold = *&a_ack_eliciting_threshold;
        let a_requested_max_ack_delay = duration_from_ffi(&a_requested_max_ack_delay);
        let this = unsafe { &mut *this };
        <noq_proto::congestion::Cubic as noq_proto::congestion::Controller>::on_ack_frequency_update(this, a_ack_eliciting_threshold, a_requested_max_ack_delay);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Cubic_Controller_window(this: *const iroh_endpoint_Cubic) -> u64 {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = <noq_proto::congestion::Cubic as noq_proto::congestion::Controller>::window(this);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Cubic_Controller_metrics(this: *const iroh_endpoint_Cubic) -> iroh_endpoint_ControllerMetrics {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = <noq_proto::congestion::Cubic as noq_proto::congestion::Controller>::metrics(this);
        iroh_endpoint_ControllerMetrics_to(&r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Cubic_Controller_clone_box(this: *const iroh_endpoint_Cubic) -> awiroh_Box<iroh_endpoint_DynController> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = <noq_proto::congestion::Cubic as noq_proto::congestion::Controller>::clone_box(this);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Cubic_Controller_initial_window(this: *const iroh_endpoint_Cubic) -> u64 {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = <noq_proto::congestion::Cubic as noq_proto::congestion::Controller>::initial_window(this);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewRenoConfig_initial_window(this: *mut iroh_endpoint_NewRenoConfig, a_value: u64) -> awiroh_Box<iroh_endpoint_NewRenoConfig> {
    crate::rt::sync(|| {
        let a_value = *&a_value;
        let this = unsafe { &mut *this };
        let r = this.initial_window(a_value);
        awiroh_Box::new(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewRenoConfig_loss_reduction_factor(this: *mut iroh_endpoint_NewRenoConfig, a_value: f32) -> awiroh_Box<iroh_endpoint_NewRenoConfig> {
    crate::rt::sync(|| {
        let a_value = *&a_value;
        let this = unsafe { &mut *this };
        let r = this.loss_reduction_factor(a_value);
        awiroh_Box::new(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewRenoConfig_clone(this: *const iroh_endpoint_NewRenoConfig) -> awiroh_Box<iroh_endpoint_NewRenoConfig> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewRenoConfig_default() -> awiroh_Box<iroh_endpoint_NewRenoConfig> {
    crate::rt::sync(|| {
        let r = <noq_proto::congestion::NewRenoConfig as Default>::default();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewRenoConfig_ControllerFactory_build(this: *mut iroh_endpoint_NewRenoConfig, a_now: std_time_Duration, a_current_mtu: u16) -> awiroh_Box<iroh_endpoint_DynController> {
    crate::rt::sync(|| {
        let this = std::sync::Arc::new(unsafe { (*this).clone() });
        let a_now = instant_from_ffi(&a_now);
        let a_current_mtu = *&a_current_mtu;
        let r = <noq_proto::congestion::NewRenoConfig as noq_proto::congestion::ControllerFactory>::build(this, a_now, a_current_mtu);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewReno_new(a_config: *const iroh_endpoint_NewRenoConfig, a_now: std_time_Duration, a_current_mtu: u16) -> awiroh_Box<iroh_endpoint_NewReno> {
    crate::rt::sync(|| {
        let a_config = std::sync::Arc::new(unsafe { (*a_config).clone() });
        let a_now = instant_from_ffi(&a_now);
        let a_current_mtu = *&a_current_mtu;
        let r = noq_proto::congestion::NewReno::new(a_config, a_now, a_current_mtu);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewReno_clone(this: *const iroh_endpoint_NewReno) -> awiroh_Box<iroh_endpoint_NewReno> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewReno_Controller_on_sent(this: *mut iroh_endpoint_NewReno, a_now: std_time_Duration, a_bytes: u64, a_largest_pn: u64) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_bytes = *&a_bytes;
        let a_largest_pn = *&a_largest_pn;
        let this = unsafe { &mut *this };
        <noq_proto::congestion::NewReno as noq_proto::congestion::Controller>::on_sent(this, a_now, a_bytes, a_largest_pn);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewReno_Controller_on_packet_sent(this: *mut iroh_endpoint_NewReno, a_now: std_time_Duration, a_bytes: u16, a_pn: u64) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_bytes = *&a_bytes;
        let a_pn = *&a_pn;
        let this = unsafe { &mut *this };
        <noq_proto::congestion::NewReno as noq_proto::congestion::Controller>::on_packet_sent(this, a_now, a_bytes, a_pn);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewReno_Controller_on_cwnd_limited(this: *mut iroh_endpoint_NewReno) {
    crate::rt::sync(|| {
        let this = unsafe { &mut *this };
        <noq_proto::congestion::NewReno as noq_proto::congestion::Controller>::on_cwnd_limited(this);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewReno_Controller_on_ack(this: *mut iroh_endpoint_NewReno, a_now: std_time_Duration, a_sent: std_time_Duration, a_bytes: u64, a_pn: u64, a_app_limited: bool, a_rtt: *const iroh_endpoint_RttEstimator) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_sent = instant_from_ffi(&a_sent);
        let a_bytes = *&a_bytes;
        let a_pn = *&a_pn;
        let a_app_limited = *&a_app_limited;
        let this = unsafe { &mut *this };
        let a_rtt = unsafe { &*a_rtt };
        <noq_proto::congestion::NewReno as noq_proto::congestion::Controller>::on_ack(this, a_now, a_sent, a_bytes, a_pn, a_app_limited, a_rtt);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewReno_Controller_on_end_acks(this: *mut iroh_endpoint_NewReno, a_now: std_time_Duration, a_in_flight: u64, a_app_limited: bool, a_largest_packet_num_acked: awiroh_Option<u64>) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_in_flight = *&a_in_flight;
        let a_app_limited = *&a_app_limited;
        let a_largest_packet_num_acked = unsafe { (&a_largest_packet_num_acked).as_option() }.map(|x| *x);
        let this = unsafe { &mut *this };
        <noq_proto::congestion::NewReno as noq_proto::congestion::Controller>::on_end_acks(this, a_now, a_in_flight, a_app_limited, a_largest_packet_num_acked);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewReno_Controller_on_congestion_event(this: *mut iroh_endpoint_NewReno, a_now: std_time_Duration, a_sent: std_time_Duration, a_is_persistent_congestion: bool, a_is_ecn: bool, a_lost_bytes: u64, a_largest_lost_pn: u64) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_sent = instant_from_ffi(&a_sent);
        let a_is_persistent_congestion = *&a_is_persistent_congestion;
        let a_is_ecn = *&a_is_ecn;
        let a_lost_bytes = *&a_lost_bytes;
        let a_largest_lost_pn = *&a_largest_lost_pn;
        let this = unsafe { &mut *this };
        <noq_proto::congestion::NewReno as noq_proto::congestion::Controller>::on_congestion_event(this, a_now, a_sent, a_is_persistent_congestion, a_is_ecn, a_lost_bytes, a_largest_lost_pn);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewReno_Controller_on_packet_lost(this: *mut iroh_endpoint_NewReno, a_lost_bytes: u16, a_pn: u64, a_now: std_time_Duration) {
    crate::rt::sync(|| {
        let a_lost_bytes = *&a_lost_bytes;
        let a_pn = *&a_pn;
        let a_now = instant_from_ffi(&a_now);
        let this = unsafe { &mut *this };
        <noq_proto::congestion::NewReno as noq_proto::congestion::Controller>::on_packet_lost(this, a_lost_bytes, a_pn, a_now);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewReno_Controller_on_spurious_congestion_event(this: *mut iroh_endpoint_NewReno) {
    crate::rt::sync(|| {
        let this = unsafe { &mut *this };
        <noq_proto::congestion::NewReno as noq_proto::congestion::Controller>::on_spurious_congestion_event(this);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewReno_Controller_on_mtu_update(this: *mut iroh_endpoint_NewReno, a_new_mtu: u16) {
    crate::rt::sync(|| {
        let a_new_mtu = *&a_new_mtu;
        let this = unsafe { &mut *this };
        <noq_proto::congestion::NewReno as noq_proto::congestion::Controller>::on_mtu_update(this, a_new_mtu);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewReno_Controller_on_ack_frequency_update(this: *mut iroh_endpoint_NewReno, a_ack_eliciting_threshold: u64, a_requested_max_ack_delay: std_time_Duration) {
    crate::rt::sync(|| {
        let a_ack_eliciting_threshold = *&a_ack_eliciting_threshold;
        let a_requested_max_ack_delay = duration_from_ffi(&a_requested_max_ack_delay);
        let this = unsafe { &mut *this };
        <noq_proto::congestion::NewReno as noq_proto::congestion::Controller>::on_ack_frequency_update(this, a_ack_eliciting_threshold, a_requested_max_ack_delay);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewReno_Controller_window(this: *const iroh_endpoint_NewReno) -> u64 {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = <noq_proto::congestion::NewReno as noq_proto::congestion::Controller>::window(this);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewReno_Controller_metrics(this: *const iroh_endpoint_NewReno) -> iroh_endpoint_ControllerMetrics {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = <noq_proto::congestion::NewReno as noq_proto::congestion::Controller>::metrics(this);
        iroh_endpoint_ControllerMetrics_to(&r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewReno_Controller_clone_box(this: *const iroh_endpoint_NewReno) -> awiroh_Box<iroh_endpoint_DynController> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = <noq_proto::congestion::NewReno as noq_proto::congestion::Controller>::clone_box(this);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewReno_Controller_initial_window(this: *const iroh_endpoint_NewReno) -> u64 {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = <noq_proto::congestion::NewReno as noq_proto::congestion::Controller>::initial_window(this);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3Config_initial_window(this: *mut iroh_endpoint_Bbr3Config, a_value: u64) -> awiroh_Box<iroh_endpoint_Bbr3Config> {
    crate::rt::sync(|| {
        let a_value = *&a_value;
        let this = unsafe { &mut *this };
        let r = this.initial_window(a_value);
        awiroh_Box::new(r.clone())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3Config_clone(this: *const iroh_endpoint_Bbr3Config) -> awiroh_Box<iroh_endpoint_Bbr3Config> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3Config_default() -> awiroh_Box<iroh_endpoint_Bbr3Config> {
    crate::rt::sync(|| {
        let r = <noq_proto::congestion::Bbr3Config as Default>::default();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3Config_ControllerFactory_build(this: *mut iroh_endpoint_Bbr3Config, a_now: std_time_Duration, a_current_mtu: u16) -> awiroh_Box<iroh_endpoint_DynController> {
    crate::rt::sync(|| {
        let this = std::sync::Arc::new(unsafe { (*this).clone() });
        let a_now = instant_from_ffi(&a_now);
        let a_current_mtu = *&a_current_mtu;
        let r = <noq_proto::congestion::Bbr3Config as noq_proto::congestion::ControllerFactory>::build(this, a_now, a_current_mtu);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3_clone(this: *const iroh_endpoint_Bbr3) -> awiroh_Box<iroh_endpoint_Bbr3> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = this.clone();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3_Controller_on_sent(this: *mut iroh_endpoint_Bbr3, a_now: std_time_Duration, a_bytes: u64, a_largest_pn: u64) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_bytes = *&a_bytes;
        let a_largest_pn = *&a_largest_pn;
        let this = unsafe { &mut *this };
        <noq_proto::congestion::Bbr3 as noq_proto::congestion::Controller>::on_sent(this, a_now, a_bytes, a_largest_pn);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3_Controller_on_packet_sent(this: *mut iroh_endpoint_Bbr3, a_now: std_time_Duration, a_bytes: u16, a_pn: u64) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_bytes = *&a_bytes;
        let a_pn = *&a_pn;
        let this = unsafe { &mut *this };
        <noq_proto::congestion::Bbr3 as noq_proto::congestion::Controller>::on_packet_sent(this, a_now, a_bytes, a_pn);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3_Controller_on_cwnd_limited(this: *mut iroh_endpoint_Bbr3) {
    crate::rt::sync(|| {
        let this = unsafe { &mut *this };
        <noq_proto::congestion::Bbr3 as noq_proto::congestion::Controller>::on_cwnd_limited(this);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3_Controller_on_ack(this: *mut iroh_endpoint_Bbr3, a_now: std_time_Duration, a_sent: std_time_Duration, a_bytes: u64, a_pn: u64, a_app_limited: bool, a_rtt: *const iroh_endpoint_RttEstimator) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_sent = instant_from_ffi(&a_sent);
        let a_bytes = *&a_bytes;
        let a_pn = *&a_pn;
        let a_app_limited = *&a_app_limited;
        let this = unsafe { &mut *this };
        let a_rtt = unsafe { &*a_rtt };
        <noq_proto::congestion::Bbr3 as noq_proto::congestion::Controller>::on_ack(this, a_now, a_sent, a_bytes, a_pn, a_app_limited, a_rtt);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3_Controller_on_end_acks(this: *mut iroh_endpoint_Bbr3, a_now: std_time_Duration, a_in_flight: u64, a_app_limited: bool, a_largest_packet_num_acked: awiroh_Option<u64>) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_in_flight = *&a_in_flight;
        let a_app_limited = *&a_app_limited;
        let a_largest_packet_num_acked = unsafe { (&a_largest_packet_num_acked).as_option() }.map(|x| *x);
        let this = unsafe { &mut *this };
        <noq_proto::congestion::Bbr3 as noq_proto::congestion::Controller>::on_end_acks(this, a_now, a_in_flight, a_app_limited, a_largest_packet_num_acked);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3_Controller_on_congestion_event(this: *mut iroh_endpoint_Bbr3, a_now: std_time_Duration, a_sent: std_time_Duration, a_is_persistent_congestion: bool, a_is_ecn: bool, a_lost_bytes: u64, a_largest_lost_pn: u64) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_sent = instant_from_ffi(&a_sent);
        let a_is_persistent_congestion = *&a_is_persistent_congestion;
        let a_is_ecn = *&a_is_ecn;
        let a_lost_bytes = *&a_lost_bytes;
        let a_largest_lost_pn = *&a_largest_lost_pn;
        let this = unsafe { &mut *this };
        <noq_proto::congestion::Bbr3 as noq_proto::congestion::Controller>::on_congestion_event(this, a_now, a_sent, a_is_persistent_congestion, a_is_ecn, a_lost_bytes, a_largest_lost_pn);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3_Controller_on_packet_lost(this: *mut iroh_endpoint_Bbr3, a_lost_bytes: u16, a_pn: u64, a_now: std_time_Duration) {
    crate::rt::sync(|| {
        let a_lost_bytes = *&a_lost_bytes;
        let a_pn = *&a_pn;
        let a_now = instant_from_ffi(&a_now);
        let this = unsafe { &mut *this };
        <noq_proto::congestion::Bbr3 as noq_proto::congestion::Controller>::on_packet_lost(this, a_lost_bytes, a_pn, a_now);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3_Controller_on_spurious_congestion_event(this: *mut iroh_endpoint_Bbr3) {
    crate::rt::sync(|| {
        let this = unsafe { &mut *this };
        <noq_proto::congestion::Bbr3 as noq_proto::congestion::Controller>::on_spurious_congestion_event(this);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3_Controller_on_mtu_update(this: *mut iroh_endpoint_Bbr3, a_new_mtu: u16) {
    crate::rt::sync(|| {
        let a_new_mtu = *&a_new_mtu;
        let this = unsafe { &mut *this };
        <noq_proto::congestion::Bbr3 as noq_proto::congestion::Controller>::on_mtu_update(this, a_new_mtu);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3_Controller_on_ack_frequency_update(this: *mut iroh_endpoint_Bbr3, a_ack_eliciting_threshold: u64, a_requested_max_ack_delay: std_time_Duration) {
    crate::rt::sync(|| {
        let a_ack_eliciting_threshold = *&a_ack_eliciting_threshold;
        let a_requested_max_ack_delay = duration_from_ffi(&a_requested_max_ack_delay);
        let this = unsafe { &mut *this };
        <noq_proto::congestion::Bbr3 as noq_proto::congestion::Controller>::on_ack_frequency_update(this, a_ack_eliciting_threshold, a_requested_max_ack_delay);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3_Controller_window(this: *const iroh_endpoint_Bbr3) -> u64 {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = <noq_proto::congestion::Bbr3 as noq_proto::congestion::Controller>::window(this);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3_Controller_metrics(this: *const iroh_endpoint_Bbr3) -> iroh_endpoint_ControllerMetrics {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = <noq_proto::congestion::Bbr3 as noq_proto::congestion::Controller>::metrics(this);
        iroh_endpoint_ControllerMetrics_to(&r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3_Controller_clone_box(this: *const iroh_endpoint_Bbr3) -> awiroh_Box<iroh_endpoint_DynController> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = <noq_proto::congestion::Bbr3 as noq_proto::congestion::Controller>::clone_box(this);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3_Controller_initial_window(this: *const iroh_endpoint_Bbr3) -> u64 {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = <noq_proto::congestion::Bbr3 as noq_proto::congestion::Controller>::initial_window(this);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_EndpointAddr_new(a_id: iroh_PublicKey) -> iroh_EndpointAddr {
    crate::rt::sync(|| {
        let a_id = iroh_PublicKey_from(&a_id);
        let r = iroh::EndpointAddr::new(a_id);
        iroh_EndpointAddr_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_EndpointAddr_from_parts(a_id: iroh_PublicKey, a_addrs: *const awiroh_Vec<iroh_TransportAddr>) -> iroh_EndpointAddr {
    crate::rt::sync(|| {
        let a_id = iroh_PublicKey_from(&a_id);
        let a_addrs = unsafe { (unsafe { &*a_addrs }).as_slice() }.iter().map(|x| iroh_TransportAddr_from(x)).collect::<Vec<_>>();
        let r = iroh::EndpointAddr::from_parts(a_id, a_addrs);
        iroh_EndpointAddr_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_EndpointAddr_with_relay_url(this: *const iroh_EndpointAddr, a_relay_url: *mut iroh_RelayUrl) -> iroh_EndpointAddr {
    crate::rt::sync(|| {
        let this = iroh_EndpointAddr_from(unsafe { &*this });
        let a_relay_url = unsafe { *Box::from_raw(a_relay_url) };
        let r = this.with_relay_url(a_relay_url);
        iroh_EndpointAddr_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_EndpointAddr_with_ip_addr(this: *const iroh_EndpointAddr, a_addr: std_net_SocketAddr) -> iroh_EndpointAddr {
    crate::rt::sync(|| {
        let this = iroh_EndpointAddr_from(unsafe { &*this });
        let a_addr = socket_addr_from_ffi(&a_addr);
        let r = this.with_ip_addr(a_addr);
        iroh_EndpointAddr_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_EndpointAddr_with_addrs(this: *const iroh_EndpointAddr, a_addrs: *const awiroh_Vec<iroh_TransportAddr>) -> iroh_EndpointAddr {
    crate::rt::sync(|| {
        let this = iroh_EndpointAddr_from(unsafe { &*this });
        let a_addrs = unsafe { (unsafe { &*a_addrs }).as_slice() }.iter().map(|x| iroh_TransportAddr_from(x)).collect::<Vec<_>>();
        let r = this.with_addrs(a_addrs);
        iroh_EndpointAddr_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_EndpointAddr_is_empty(this: *const iroh_EndpointAddr) -> bool {
    crate::rt::sync(|| {
        let this = iroh_EndpointAddr_from(unsafe { &*this });
        let r = (&this).is_empty();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_EndpointAddr_ip_addrs(this: *const iroh_EndpointAddr) -> awiroh_Vec<std_net_SocketAddr> {
    crate::rt::sync(|| {
        let this = iroh_EndpointAddr_from(unsafe { &*this });
        let r = (&this).ip_addrs();
        awiroh_Vec::new(r.map(|x| socket_addr_to_ffi(x.clone())).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_EndpointAddr_relay_urls(this: *const iroh_EndpointAddr) -> awiroh_Vec<awiroh_Box<iroh_RelayUrl>> {
    crate::rt::sync(|| {
        let this = iroh_EndpointAddr_from(unsafe { &*this });
        let r = (&this).relay_urls();
        awiroh_Vec::new(r.map(|x| awiroh_Box::new(x.clone())).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_EndpointAddr_from_0(a_value: iroh_PublicKey) -> iroh_EndpointAddr {
    crate::rt::sync(|| {
        let a_value = iroh_PublicKey_from(&a_value);
        let r = <iroh::EndpointAddr as From<_>>::from(a_value);
        iroh_EndpointAddr_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayConfig_new(a_url: *mut iroh_RelayUrl, a_quic: awiroh_Option<iroh_RelayQuicConfig>) -> iroh_RelayConfig {
    crate::rt::sync(|| {
        let a_url = unsafe { *Box::from_raw(a_url) };
        let a_quic = unsafe { (&a_quic).as_option() }.map(|x| iroh_RelayQuicConfig_from(x));
        let r = iroh::RelayConfig::new(a_url, a_quic);
        iroh_RelayConfig_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayConfig_from_1(a_value: *mut iroh_RelayUrl) -> iroh_RelayConfig {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::RelayConfig as From<_>>::from(a_value);
        iroh_RelayConfig_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayQuicConfig_new(a_port: u16) -> iroh_RelayQuicConfig {
    crate::rt::sync(|| {
        let a_port = *&a_port;
        let r = iroh_relay::RelayQuicConfig::new(a_port);
        iroh_RelayQuicConfig_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayQuicConfig_default() -> iroh_RelayQuicConfig {
    crate::rt::sync(|| {
        let r = <iroh_relay::RelayQuicConfig as Default>::default();
        iroh_RelayQuicConfig_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointInfo_new(a_endpoint_id: iroh_PublicKey) -> iroh_endpoint_info_EndpointInfo {
    crate::rt::sync(|| {
        let a_endpoint_id = iroh_PublicKey_from(&a_endpoint_id);
        let r = iroh::endpoint_info::EndpointInfo::new(a_endpoint_id);
        iroh_endpoint_info_EndpointInfo_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointInfo_from_parts(a_endpoint_id: iroh_PublicKey, a_data: *mut iroh_endpoint_info_EndpointData) -> iroh_endpoint_info_EndpointInfo {
    crate::rt::sync(|| {
        let a_endpoint_id = iroh_PublicKey_from(&a_endpoint_id);
        let a_data = unsafe { *Box::from_raw(a_data) };
        let r = iroh::endpoint_info::EndpointInfo::from_parts(a_endpoint_id, a_data);
        iroh_endpoint_info_EndpointInfo_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointInfo_with_relay_url(this: *const iroh_endpoint_info_EndpointInfo, a_relay_url: *mut iroh_RelayUrl) -> iroh_endpoint_info_EndpointInfo {
    crate::rt::sync(|| {
        let this = iroh_endpoint_info_EndpointInfo_from(unsafe { &*this });
        let a_relay_url = unsafe { *Box::from_raw(a_relay_url) };
        let r = this.with_relay_url(a_relay_url);
        iroh_endpoint_info_EndpointInfo_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointInfo_with_ip_addrs(this: *const iroh_endpoint_info_EndpointInfo, a_addrs: *const awiroh_Vec<std_net_SocketAddr>) -> iroh_endpoint_info_EndpointInfo {
    crate::rt::sync(|| {
        let this = iroh_endpoint_info_EndpointInfo_from(unsafe { &*this });
        let a_addrs = unsafe { (unsafe { &*a_addrs }).as_slice() }.iter().map(|x| socket_addr_from_ffi(x)).collect::<Vec<_>>();
        let r = this.with_ip_addrs(a_addrs);
        iroh_endpoint_info_EndpointInfo_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointInfo_with_user_data(this: *const iroh_endpoint_info_EndpointInfo, a_user_data: *mut iroh_endpoint_info_UserData) -> iroh_endpoint_info_EndpointInfo {
    crate::rt::sync(|| {
        let this = iroh_endpoint_info_EndpointInfo_from(unsafe { &*this });
        let a_user_data = std::mem::ManuallyDrop::new(awiroh_Box(a_user_data));
        let a_user_data = if (&*a_user_data).is_null() { None } else { Some(unsafe { (&*a_user_data).as_ref() }.clone()) };
        let r = this.with_user_data(a_user_data);
        iroh_endpoint_info_EndpointInfo_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointInfo_to_endpoint_addr(this: *const iroh_endpoint_info_EndpointInfo) -> iroh_EndpointAddr {
    crate::rt::sync(|| {
        let this = iroh_endpoint_info_EndpointInfo_from(unsafe { &*this });
        let r = (&this).to_endpoint_addr();
        iroh_EndpointAddr_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointInfo_into_endpoint_addr(this: *const iroh_endpoint_info_EndpointInfo) -> iroh_EndpointAddr {
    crate::rt::sync(|| {
        let this = iroh_endpoint_info_EndpointInfo_from(unsafe { &*this });
        let r = this.into_endpoint_addr();
        iroh_EndpointAddr_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointInfo_addrs(this: *const iroh_endpoint_info_EndpointInfo) -> awiroh_Vec<iroh_TransportAddr> {
    crate::rt::sync(|| {
        let this = iroh_endpoint_info_EndpointInfo_from(unsafe { &*this });
        let r = (&this).addrs();
        awiroh_Vec::new(r.map(|x| iroh_TransportAddr_to(x.clone())).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointInfo_relay_urls(this: *const iroh_endpoint_info_EndpointInfo) -> awiroh_Vec<awiroh_Box<iroh_RelayUrl>> {
    crate::rt::sync(|| {
        let this = iroh_endpoint_info_EndpointInfo_from(unsafe { &*this });
        let r = (&this).relay_urls();
        awiroh_Vec::new(r.map(|x| awiroh_Box::new(x.clone())).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointInfo_user_data(this: *const iroh_endpoint_info_EndpointInfo) -> awiroh_Box<iroh_endpoint_info_UserData> {
    crate::rt::sync(|| {
        let this = iroh_endpoint_info_EndpointInfo_from(unsafe { &*this });
        let r = (&this).user_data();
        match r { Some(x) => awiroh_Box::new(x.clone()), None => awiroh_Box::null() }
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointInfo_ip_addrs(this: *const iroh_endpoint_info_EndpointInfo) -> awiroh_Vec<std_net_SocketAddr> {
    crate::rt::sync(|| {
        let this = iroh_endpoint_info_EndpointInfo_from(unsafe { &*this });
        let r = (&this).ip_addrs();
        awiroh_Vec::new(r.map(|x| socket_addr_to_ffi(x.clone())).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointInfo_to_txt_strings(this: *const iroh_endpoint_info_EndpointInfo) -> awiroh_Vec<awiroh_String> {
    crate::rt::sync(|| {
        let this = iroh_endpoint_info_EndpointInfo_from(unsafe { &*this });
        let r = (&this).to_txt_strings();
        awiroh_Vec::new((r).into_iter().map(|x| awiroh_String::new(String::from(x))).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointInfo_from_0(a_value: *const iroh_endpoint_info_EndpointInfo) -> iroh_endpoint_info_EndpointInfo {
    crate::rt::sync(|| {
        let a_value = iroh_endpoint_info_EndpointInfo_from(unsafe { &*a_value });
        let r = <iroh::endpoint_info::EndpointInfo as From<_>>::from(a_value);
        iroh_endpoint_info_EndpointInfo_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointInfo_from_1(a_value: *const iroh_EndpointAddr) -> iroh_endpoint_info_EndpointInfo {
    crate::rt::sync(|| {
        let a_value = iroh_EndpointAddr_from(unsafe { &*a_value });
        let r = <iroh::endpoint_info::EndpointInfo as From<_>>::from(a_value);
        iroh_endpoint_info_EndpointInfo_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NetReportConfig_minimal() -> iroh_endpoint_NetReportConfig {
    crate::rt::sync(|| {
        let r = iroh::endpoint::NetReportConfig::minimal();
        iroh_endpoint_NetReportConfig_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NetReportConfig_default() -> iroh_endpoint_NetReportConfig {
    crate::rt::sync(|| {
        let r = <iroh::endpoint::NetReportConfig as Default>::default();
        iroh_endpoint_NetReportConfig_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ApplicationClose_to_string(this: *const iroh_endpoint_ApplicationClose) -> awiroh_String {
    crate::rt::sync(|| {
        let this = iroh_endpoint_ApplicationClose_from(unsafe { &*this });
        let r = (&this).to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ConnectionStats_default() -> iroh_endpoint_ConnectionStats {
    crate::rt::sync(|| {
        let r = <iroh::endpoint::ConnectionStats as Default>::default();
        iroh_endpoint_ConnectionStats_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ControllerMetrics_default() -> iroh_endpoint_ControllerMetrics {
    crate::rt::sync(|| {
        let r = <iroh::endpoint::ControllerMetrics as Default>::default();
        iroh_endpoint_ControllerMetrics_to(&r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_FrameStats_default() -> iroh_endpoint_FrameStats {
    crate::rt::sync(|| {
        let r = <iroh::endpoint::FrameStats as Default>::default();
        iroh_endpoint_FrameStats_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathStats_default() -> iroh_endpoint_PathStats {
    crate::rt::sync(|| {
        let r = <iroh::endpoint::PathStats as Default>::default();
        iroh_endpoint_PathStats_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_UdpStats_default() -> iroh_endpoint_UdpStats {
    crate::rt::sync(|| {
        let r = <iroh::endpoint::UdpStats as Default>::default();
        iroh_endpoint_UdpStats_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_TransportError_new(a_code: iroh_endpoint_TransportErrorCode, a_reason: *const awiroh_String) -> iroh_endpoint_TransportError {
    crate::rt::sync(|| {
        let a_code = iroh_endpoint_TransportErrorCode_from(&a_code);
        let a_reason = unsafe { (unsafe { &*a_reason }).as_str() }.to_owned();
        let r = iroh::endpoint::TransportError::new(a_code, a_reason);
        iroh_endpoint_TransportError_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_unstable_net_report_NetReport_has_udp(this: *const iroh_unstable_net_report_NetReport) -> bool {
    crate::rt::sync(|| {
        let this = iroh_unstable_net_report_NetReport_from(unsafe { &*this });
        let r = (&this).has_udp();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_unstable_net_report_NetReport_mapping_varies_by_dest(this: *const iroh_unstable_net_report_NetReport) -> awiroh_Option<bool> {
    crate::rt::sync(|| {
        let this = iroh_unstable_net_report_NetReport_from(unsafe { &*this });
        let r = (&this).mapping_varies_by_dest();
        awiroh_Option::new((r).map(|x| x))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_unstable_net_report_NetReport_default() -> iroh_unstable_net_report_NetReport {
    crate::rt::sync(|| {
        let r = <iroh::unstable_net_report::NetReport as Default>::default();
        iroh_unstable_net_report_NetReport_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_unstable_net_report_NetReport_to_string(this: *const iroh_unstable_net_report_NetReport) -> awiroh_String {
    crate::rt::sync(|| {
        let this = iroh_unstable_net_report_NetReport_from(unsafe { &*this });
        let r = (&this).to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_ServiceLabels_new(a_service: *const awiroh_String) -> iroh_address_lookup_ServiceLabels {
    crate::rt::sync(|| {
        let a_service = unsafe { (unsafe { &*a_service }).as_str() }.to_owned();
        let r = iroh::address_lookup::ServiceLabels::new(a_service);
        iroh_address_lookup_ServiceLabels_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_metrics_AddressLookupMetrics_default() -> iroh_metrics_AddressLookupMetrics {
    crate::rt::sync(|| {
        let r = <iroh::metrics::AddressLookupMetrics as Default>::default();
        iroh_metrics_AddressLookupMetrics_to(&r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_metrics_NetReportMetrics_default() -> iroh_metrics_NetReportMetrics {
    crate::rt::sync(|| {
        let r = <iroh::metrics::NetReportMetrics as Default>::default();
        iroh_metrics_NetReportMetrics_to(&r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_metrics_SocketMetrics_default() -> iroh_metrics_SocketMetrics {
    crate::rt::sync(|| {
        let r = <iroh::metrics::SocketMetrics as Default>::default();
        iroh_metrics_SocketMetrics_to(&r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_metrics_EndpointMetrics_default() -> iroh_metrics_EndpointMetrics {
    crate::rt::sync(|| {
        let r = <iroh::metrics::EndpointMetrics as Default>::default();
        iroh_metrics_EndpointMetrics_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_PublicKey_as_bytes(this: iroh_PublicKey) -> awiroh_Vec<u8> {
    crate::rt::sync(|| {
        let this = iroh_PublicKey_from(&this);
        let r = (&this).as_bytes();
        awiroh_Vec::new(r.to_vec())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_PublicKey_from_bytes(a_bytes_ptr: *const u8) -> awiroh_Result<iroh_PublicKey, iroh_KeyParsingError> {
    crate::rt::sync(|| {
        let a_bytes = unsafe { *(a_bytes_ptr as *const [u8; 32]) };
        let r = iroh::PublicKey::from_bytes(&a_bytes);
        awiroh_Result::new(r.map(|v| iroh_PublicKey_to(v)).map_err(|e| iroh_KeyParsingError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_PublicKey_verify(this: iroh_PublicKey, a_message_ptr: *const u8, a_message_len: usize, a_signature: iroh_Signature) -> awiroh_Result<awiroh_Unit, awiroh_Box<iroh_SignatureError>> {
    crate::rt::sync(|| {
        let this = iroh_PublicKey_from(&this);
        let a_signature = iroh_Signature_from(&a_signature);
        let a_message = unsafe { slice_from_raw(a_message_ptr, a_message_len) };
        let r = (&this).verify(a_message, &a_signature);
        awiroh_Result::new(r.map(|v| awiroh_Unit::default()).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_PublicKey_fmt_short(this: iroh_PublicKey) -> awiroh_String {
    crate::rt::sync(|| {
        let this = iroh_PublicKey_from(&this);
        let r = (&this).fmt_short();
        awiroh_String::new((r).to_string())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_PublicKey_to_z32(this: iroh_PublicKey) -> awiroh_String {
    crate::rt::sync(|| {
        let this = iroh_PublicKey_from(&this);
        let r = (&this).to_z32();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_PublicKey_from_z32(a_s: *const awiroh_String) -> awiroh_Result<iroh_PublicKey, iroh_KeyParsingError> {
    crate::rt::sync(|| {
        let a_s = unsafe { (unsafe { &*a_s }).as_str() }.to_owned();
        let r = iroh::PublicKey::from_z32(a_s.as_str());
        awiroh_Result::new(r.map(|v| iroh_PublicKey_to(v)).map_err(|e| iroh_KeyParsingError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_PublicKey_from_0(a_value: iroh_PublicKey) -> iroh_PublicKey {
    crate::rt::sync(|| {
        let a_value = iroh_PublicKey_from(&a_value);
        let r = <iroh::PublicKey as From<_>>::from(a_value);
        iroh_PublicKey_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_PublicKey_eq(this: iroh_PublicKey, a_other: iroh_PublicKey) -> bool {
    crate::rt::sync(|| {
        let this = iroh_PublicKey_from(&this);
        let a_other = iroh_PublicKey_from(&a_other);
        let r = PartialEq::eq((&this), &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_PublicKey_cmp(this: iroh_PublicKey, a_other: iroh_PublicKey) -> i8 {
    crate::rt::sync(|| {
        let this = iroh_PublicKey_from(&this);
        let a_other = iroh_PublicKey_from(&a_other);
        let r = (Ord::cmp((&this), &a_other) as i8);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_PublicKey_hash(this: iroh_PublicKey) -> u64 {
    crate::rt::sync(|| {
        let this = iroh_PublicKey_from(&this);
        let r = { use std::hash::{Hash, Hasher}; let mut h = std::collections::hash_map::DefaultHasher::new(); (&this).hash(&mut h); h.finish() };
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_PublicKey_try_from_0(a_value_ptr: *const u8, a_value_len: usize) -> awiroh_Result<iroh_PublicKey, iroh_KeyParsingError> {
    crate::rt::sync(|| {
        let a_value = unsafe { slice_from_raw(a_value_ptr, a_value_len) };
        let r = <iroh::PublicKey as TryFrom<_>>::try_from(a_value);
        awiroh_Result::new(r.map(|v| iroh_PublicKey_to(v)).map_err(|e| iroh_KeyParsingError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_PublicKey_try_from_1(a_value_ptr: *const u8) -> awiroh_Result<iroh_PublicKey, iroh_KeyParsingError> {
    crate::rt::sync(|| {
        let a_value = unsafe { *(a_value_ptr as *const [u8; 32]) };
        let r = <iroh::PublicKey as TryFrom<_>>::try_from(&a_value);
        awiroh_Result::new(r.map(|v| iroh_PublicKey_to(v)).map_err(|e| iroh_KeyParsingError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_PublicKey_to_string(this: iroh_PublicKey) -> awiroh_String {
    crate::rt::sync(|| {
        let this = iroh_PublicKey_from(&this);
        let r = (&this).to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_PublicKey_from_str(a_s: *const awiroh_String) -> awiroh_Result<iroh_PublicKey, iroh_KeyParsingError> {
    crate::rt::sync(|| {
        let a_s = unsafe { (unsafe { &*a_s }).as_str() }.to_owned();
        let r = <iroh::PublicKey as std::str::FromStr>::from_str(a_s.as_str());
        awiroh_Result::new(r.map(|v| iroh_PublicKey_to(v)).map_err(|e| iroh_KeyParsingError_to(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_Signature_to_bytes(this: iroh_Signature) -> awiroh_Vec<u8> {
    crate::rt::sync(|| {
        let this = iroh_Signature_from(&this);
        let r = (&this).to_bytes();
        awiroh_Vec::new(r.to_vec())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_Signature_from_bytes(a_bytes_ptr: *const u8) -> iroh_Signature {
    crate::rt::sync(|| {
        let a_bytes = unsafe { *(a_bytes_ptr as *const [u8; 64]) };
        let r = iroh::Signature::from_bytes(&a_bytes);
        iroh_Signature_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_Signature_eq(this: iroh_Signature, a_other: iroh_Signature) -> bool {
    crate::rt::sync(|| {
        let this = iroh_Signature_from(&this);
        let a_other = iroh_Signature_from(&a_other);
        let r = PartialEq::eq((&this), &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_Signature_to_string(this: iroh_Signature) -> awiroh_String {
    crate::rt::sync(|| {
        let this = iroh_Signature_from(&this);
        let r = (&this).to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_from_u32(a_x: u32) -> iroh_endpoint_VarInt {
    crate::rt::sync(|| {
        let a_x = *&a_x;
        let r = iroh::endpoint::VarInt::from_u32(a_x);
        iroh_endpoint_VarInt_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_from_u64(a_x: u64) -> awiroh_Result<iroh_endpoint_VarInt, awiroh_Box<iroh_endpoint_VarIntBoundsExceeded>> {
    crate::rt::sync(|| {
        let a_x = *&a_x;
        let r = iroh::endpoint::VarInt::from_u64(a_x);
        awiroh_Result::new(r.map(|v| iroh_endpoint_VarInt_to(v)).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_from_u64_unchecked(a_x: u64) -> iroh_endpoint_VarInt {
    crate::rt::sync(|| {
        let a_x = *&a_x;
        let r = unsafe { iroh::endpoint::VarInt::from_u64_unchecked(a_x) };
        iroh_endpoint_VarInt_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_into_inner(this: iroh_endpoint_VarInt) -> u64 {
    crate::rt::sync(|| {
        let this = iroh_endpoint_VarInt_from(&this);
        let r = this.into_inner();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_saturating_add(this: iroh_endpoint_VarInt, a_rhs: iroh_endpoint_VarInt) -> iroh_endpoint_VarInt {
    crate::rt::sync(|| {
        let this = iroh_endpoint_VarInt_from(&this);
        let a_rhs = iroh_endpoint_VarInt_from(&a_rhs);
        let r = this.saturating_add(a_rhs);
        iroh_endpoint_VarInt_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_default() -> iroh_endpoint_VarInt {
    crate::rt::sync(|| {
        let r = <iroh::endpoint::VarInt as Default>::default();
        iroh_endpoint_VarInt_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_eq(this: iroh_endpoint_VarInt, a_other: iroh_endpoint_VarInt) -> bool {
    crate::rt::sync(|| {
        let this = iroh_endpoint_VarInt_from(&this);
        let a_other = iroh_endpoint_VarInt_from(&a_other);
        let r = PartialEq::eq((&this), &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_cmp(this: iroh_endpoint_VarInt, a_other: iroh_endpoint_VarInt) -> i8 {
    crate::rt::sync(|| {
        let this = iroh_endpoint_VarInt_from(&this);
        let a_other = iroh_endpoint_VarInt_from(&a_other);
        let r = (Ord::cmp((&this), &a_other) as i8);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_hash(this: iroh_endpoint_VarInt) -> u64 {
    crate::rt::sync(|| {
        let this = iroh_endpoint_VarInt_from(&this);
        let r = { use std::hash::{Hash, Hasher}; let mut h = std::collections::hash_map::DefaultHasher::new(); (&this).hash(&mut h); h.finish() };
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_from_0(a_value: iroh_endpoint_VarInt) -> iroh_endpoint_VarInt {
    crate::rt::sync(|| {
        let a_value = iroh_endpoint_VarInt_from(&a_value);
        let r = <iroh::endpoint::VarInt as From<_>>::from(a_value);
        iroh_endpoint_VarInt_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_from_1(a_value: u8) -> iroh_endpoint_VarInt {
    crate::rt::sync(|| {
        let a_value = *&a_value;
        let r = <iroh::endpoint::VarInt as From<_>>::from(a_value);
        iroh_endpoint_VarInt_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_from_2(a_value: u16) -> iroh_endpoint_VarInt {
    crate::rt::sync(|| {
        let a_value = *&a_value;
        let r = <iroh::endpoint::VarInt as From<_>>::from(a_value);
        iroh_endpoint_VarInt_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_from_3(a_value: u32) -> iroh_endpoint_VarInt {
    crate::rt::sync(|| {
        let a_value = *&a_value;
        let r = <iroh::endpoint::VarInt as From<_>>::from(a_value);
        iroh_endpoint_VarInt_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_try_from_0(a_value: u64) -> awiroh_Result<iroh_endpoint_VarInt, awiroh_Box<iroh_endpoint_VarIntBoundsExceeded>> {
    crate::rt::sync(|| {
        let a_value = *&a_value;
        let r = <iroh::endpoint::VarInt as TryFrom<_>>::try_from(a_value);
        awiroh_Result::new(r.map(|v| iroh_endpoint_VarInt_to(v)).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_try_from_2(a_value: usize) -> awiroh_Result<iroh_endpoint_VarInt, awiroh_Box<iroh_endpoint_VarIntBoundsExceeded>> {
    crate::rt::sync(|| {
        let a_value = *&a_value;
        let r = <iroh::endpoint::VarInt as TryFrom<_>>::try_from(a_value);
        awiroh_Result::new(r.map(|v| iroh_endpoint_VarInt_to(v)).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_to_string(this: iroh_endpoint_VarInt) -> awiroh_String {
    crate::rt::sync(|| {
        let this = iroh_endpoint_VarInt_from(&this);
        let r = (&this).to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_from_4(a_value: iroh_endpoint_VarInt) -> iroh_endpoint_VarInt {
    crate::rt::sync(|| {
        let a_value = iroh_endpoint_VarInt_from(&a_value);
        let r = <iroh::endpoint::VarInt as From<_>>::from(a_value);
        iroh_endpoint_VarInt_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_from_5(a_value: iroh_endpoint_VarInt) -> iroh_endpoint_VarInt {
    crate::rt::sync(|| {
        let a_value = iroh_endpoint_VarInt_from(&a_value);
        let r = <iroh::endpoint::VarInt as From<_>>::from(a_value);
        iroh_endpoint_VarInt_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_from_6(a_value: iroh_endpoint_TransportErrorCode) -> iroh_endpoint_VarInt {
    crate::rt::sync(|| {
        let a_value = iroh_endpoint_TransportErrorCode_from(&a_value);
        let r = <iroh::endpoint::VarInt as From<_>>::from(a_value);
        iroh_endpoint_VarInt_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_from_7(a_value: iroh_endpoint_StreamId) -> iroh_endpoint_VarInt {
    crate::rt::sync(|| {
        let a_value = iroh_endpoint_StreamId_from(&a_value);
        let r = <iroh::endpoint::VarInt as From<_>>::from(a_value);
        iroh_endpoint_VarInt_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarInt_from_8(a_value: iroh_endpoint_VarInt) -> iroh_endpoint_VarInt {
    crate::rt::sync(|| {
        let a_value = iroh_endpoint_VarInt_from(&a_value);
        let r = <iroh::endpoint::VarInt as From<_>>::from(a_value);
        iroh_endpoint_VarInt_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathId_saturating_add(this: iroh_endpoint_PathId, a_rhs: iroh_endpoint_PathId) -> iroh_endpoint_PathId {
    crate::rt::sync(|| {
        let this = iroh_endpoint_PathId_from(&this);
        let a_rhs = iroh_endpoint_PathId_from(&a_rhs);
        let r = this.saturating_add(a_rhs);
        iroh_endpoint_PathId_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathId_saturating_sub(this: iroh_endpoint_PathId, a_rhs: iroh_endpoint_PathId) -> iroh_endpoint_PathId {
    crate::rt::sync(|| {
        let this = iroh_endpoint_PathId_from(&this);
        let a_rhs = iroh_endpoint_PathId_from(&a_rhs);
        let r = this.saturating_sub(a_rhs);
        iroh_endpoint_PathId_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathId_eq(this: iroh_endpoint_PathId, a_other: iroh_endpoint_PathId) -> bool {
    crate::rt::sync(|| {
        let this = iroh_endpoint_PathId_from(&this);
        let a_other = iroh_endpoint_PathId_from(&a_other);
        let r = PartialEq::eq((&this), &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathId_cmp(this: iroh_endpoint_PathId, a_other: iroh_endpoint_PathId) -> i8 {
    crate::rt::sync(|| {
        let this = iroh_endpoint_PathId_from(&this);
        let a_other = iroh_endpoint_PathId_from(&a_other);
        let r = (Ord::cmp((&this), &a_other) as i8);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathId_default() -> iroh_endpoint_PathId {
    crate::rt::sync(|| {
        let r = <iroh::endpoint::PathId as Default>::default();
        iroh_endpoint_PathId_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathId_hash(this: iroh_endpoint_PathId) -> u64 {
    crate::rt::sync(|| {
        let this = iroh_endpoint_PathId_from(&this);
        let r = { use std::hash::{Hash, Hasher}; let mut h = std::collections::hash_map::DefaultHasher::new(); (&this).hash(&mut h); h.finish() };
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathId_to_string(this: iroh_endpoint_PathId) -> awiroh_String {
    crate::rt::sync(|| {
        let this = iroh_endpoint_PathId_from(&this);
        let r = (&this).to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_StreamId_new(a_initiator: iroh_endpoint_Side, a_dir: iroh_endpoint_Dir, a_index: u64) -> iroh_endpoint_StreamId {
    crate::rt::sync(|| {
        let a_initiator = iroh_endpoint_Side_from(&a_initiator);
        let a_dir = iroh_endpoint_Dir_from(&a_dir);
        let a_index = *&a_index;
        let r = iroh::endpoint::StreamId::new(a_initiator, a_dir, a_index);
        iroh_endpoint_StreamId_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_StreamId_initiator(this: iroh_endpoint_StreamId) -> iroh_endpoint_Side {
    crate::rt::sync(|| {
        let this = iroh_endpoint_StreamId_from(&this);
        let r = this.initiator();
        iroh_endpoint_Side_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_StreamId_dir(this: iroh_endpoint_StreamId) -> iroh_endpoint_Dir {
    crate::rt::sync(|| {
        let this = iroh_endpoint_StreamId_from(&this);
        let r = this.dir();
        iroh_endpoint_Dir_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_StreamId_index(this: iroh_endpoint_StreamId) -> u64 {
    crate::rt::sync(|| {
        let this = iroh_endpoint_StreamId_from(&this);
        let r = this.index();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_StreamId_eq(this: iroh_endpoint_StreamId, a_other: iroh_endpoint_StreamId) -> bool {
    crate::rt::sync(|| {
        let this = iroh_endpoint_StreamId_from(&this);
        let a_other = iroh_endpoint_StreamId_from(&a_other);
        let r = PartialEq::eq((&this), &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_StreamId_cmp(this: iroh_endpoint_StreamId, a_other: iroh_endpoint_StreamId) -> i8 {
    crate::rt::sync(|| {
        let this = iroh_endpoint_StreamId_from(&this);
        let a_other = iroh_endpoint_StreamId_from(&a_other);
        let r = (Ord::cmp((&this), &a_other) as i8);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_StreamId_hash(this: iroh_endpoint_StreamId) -> u64 {
    crate::rt::sync(|| {
        let this = iroh_endpoint_StreamId_from(&this);
        let r = { use std::hash::{Hash, Hasher}; let mut h = std::collections::hash_map::DefaultHasher::new(); (&this).hash(&mut h); h.finish() };
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_StreamId_to_string(this: iroh_endpoint_StreamId) -> awiroh_String {
    crate::rt::sync(|| {
        let this = iroh_endpoint_StreamId_from(&this);
        let r = (&this).to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_StreamId_from_0(a_value: iroh_endpoint_StreamId) -> iroh_endpoint_StreamId {
    crate::rt::sync(|| {
        let a_value = iroh_endpoint_StreamId_from(&a_value);
        let r = <iroh::endpoint::StreamId as From<_>>::from(a_value);
        iroh_endpoint_StreamId_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_StreamId_from_1(a_value: iroh_endpoint_VarInt) -> iroh_endpoint_StreamId {
    crate::rt::sync(|| {
        let a_value = iroh_endpoint_VarInt_from(&a_value);
        let r = <iroh::endpoint::StreamId as From<_>>::from(a_value);
        iroh_endpoint_StreamId_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_StreamId_from_2(a_value: iroh_endpoint_StreamId) -> iroh_endpoint_StreamId {
    crate::rt::sync(|| {
        let a_value = iroh_endpoint_StreamId_from(&a_value);
        let r = <iroh::endpoint::StreamId as From<_>>::from(a_value);
        iroh_endpoint_StreamId_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_TransportErrorCode_crypto(a_code: u8) -> iroh_endpoint_TransportErrorCode {
    crate::rt::sync(|| {
        let a_code = *&a_code;
        let r = iroh::endpoint::TransportErrorCode::crypto(a_code);
        iroh_endpoint_TransportErrorCode_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_TransportErrorCode_eq(this: iroh_endpoint_TransportErrorCode, a_other: iroh_endpoint_TransportErrorCode) -> bool {
    crate::rt::sync(|| {
        let this = iroh_endpoint_TransportErrorCode_from(&this);
        let a_other = iroh_endpoint_TransportErrorCode_from(&a_other);
        let r = PartialEq::eq((&this), &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_TransportErrorCode_from_0(a_value: iroh_endpoint_TransportErrorCode) -> iroh_endpoint_TransportErrorCode {
    crate::rt::sync(|| {
        let a_value = iroh_endpoint_TransportErrorCode_from(&a_value);
        let r = <iroh::endpoint::TransportErrorCode as From<_>>::from(a_value);
        iroh_endpoint_TransportErrorCode_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_TransportErrorCode_from_1(a_value: iroh_endpoint_VarInt) -> iroh_endpoint_TransportErrorCode {
    crate::rt::sync(|| {
        let a_value = iroh_endpoint_VarInt_from(&a_value);
        let r = <iroh::endpoint::TransportErrorCode as From<_>>::from(a_value);
        iroh_endpoint_TransportErrorCode_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_TransportErrorCode_from_2(a_value: iroh_endpoint_TransportErrorCode) -> iroh_endpoint_TransportErrorCode {
    crate::rt::sync(|| {
        let a_value = iroh_endpoint_TransportErrorCode_from(&a_value);
        let r = <iroh::endpoint::TransportErrorCode as From<_>>::from(a_value);
        iroh_endpoint_TransportErrorCode_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_TransportErrorCode_to_string(this: iroh_endpoint_TransportErrorCode) -> awiroh_String {
    crate::rt::sync(|| {
        let this = iroh_endpoint_TransportErrorCode_from(&this);
        let r = (&this).to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_IdleTimeout_default() -> iroh_endpoint_IdleTimeout {
    crate::rt::sync(|| {
        let r = <iroh::endpoint::IdleTimeout as Default>::default();
        iroh_endpoint_IdleTimeout_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_IdleTimeout_hash(this: iroh_endpoint_IdleTimeout) -> u64 {
    crate::rt::sync(|| {
        let this = iroh_endpoint_IdleTimeout_from(&this);
        let r = { use std::hash::{Hash, Hasher}; let mut h = std::collections::hash_map::DefaultHasher::new(); (&this).hash(&mut h); h.finish() };
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_IdleTimeout_cmp(this: iroh_endpoint_IdleTimeout, a_other: iroh_endpoint_IdleTimeout) -> i8 {
    crate::rt::sync(|| {
        let this = iroh_endpoint_IdleTimeout_from(&this);
        let a_other = iroh_endpoint_IdleTimeout_from(&a_other);
        let r = (Ord::cmp((&this), &a_other) as i8);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_IdleTimeout_eq(this: iroh_endpoint_IdleTimeout, a_other: iroh_endpoint_IdleTimeout) -> bool {
    crate::rt::sync(|| {
        let this = iroh_endpoint_IdleTimeout_from(&this);
        let a_other = iroh_endpoint_IdleTimeout_from(&a_other);
        let r = PartialEq::eq((&this), &a_other);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_IdleTimeout_from_0(a_value: iroh_endpoint_VarInt) -> iroh_endpoint_IdleTimeout {
    crate::rt::sync(|| {
        let a_value = iroh_endpoint_VarInt_from(&a_value);
        let r = <iroh::endpoint::IdleTimeout as From<_>>::from(a_value);
        iroh_endpoint_IdleTimeout_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_IdleTimeout_try_from_0(a_value: std_time_Duration) -> awiroh_Result<iroh_endpoint_IdleTimeout, awiroh_Box<iroh_endpoint_VarIntBoundsExceeded>> {
    crate::rt::sync(|| {
        let a_value = duration_from_ffi(&a_value);
        let r = <iroh::endpoint::IdleTimeout as TryFrom<_>>::try_from(a_value);
        awiroh_Result::new(r.map(|v| iroh_endpoint_IdleTimeout_to(v)).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_DirectAddrType_to_string(this: iroh_endpoint_DirectAddrType) -> awiroh_String {
    crate::rt::sync(|| {
        let this = iroh_endpoint_DirectAddrType_from(&this);
        let r = (&this).to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PortmapperConfig_default() -> iroh_endpoint_PortmapperConfig {
    crate::rt::sync(|| {
        let r = <iroh::endpoint::PortmapperConfig as Default>::default();
        iroh_endpoint_PortmapperConfig_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_unstable_net_report_Probe_to_string(this: iroh_unstable_net_report_Probe) -> awiroh_String {
    crate::rt::sync(|| {
        let this = iroh_unstable_net_report_Probe_from(&this);
        let r = (&this).to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_FallbackMode_default() -> iroh_dns_FallbackMode {
    crate::rt::sync(|| {
        let r = <iroh::dns::FallbackMode as Default>::default();
        iroh_dns_FallbackMode_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsProtocol_default() -> iroh_dns_DnsProtocol {
    crate::rt::sync(|| {
        let r = <iroh::dns::DnsProtocol as Default>::default();
        iroh_dns_DnsProtocol_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayProtocolVersion_all() -> awiroh_Vec<awiroh_String> {
    crate::rt::sync(|| {
        let r = iroh::RelayProtocolVersion::all();
        awiroh_Vec::new(r.map(|x| awiroh_String::new(String::from(x))).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayProtocolVersion_at_least(a_min: iroh_RelayProtocolVersion) -> awiroh_Vec<iroh_RelayProtocolVersion> {
    crate::rt::sync(|| {
        let a_min = iroh_RelayProtocolVersion_from(&a_min);
        let r = iroh::RelayProtocolVersion::at_least(a_min);
        awiroh_Vec::new(r.map(|x| iroh_RelayProtocolVersion_to(x)).collect())
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayProtocolVersion_all_joined() -> awiroh_String {
    crate::rt::sync(|| {
        let r = iroh::RelayProtocolVersion::all_joined();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayProtocolVersion_to_str(this: iroh_RelayProtocolVersion) -> awiroh_String {
    crate::rt::sync(|| {
        let this = iroh_RelayProtocolVersion_from(&this);
        let r = (&this).to_str();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayProtocolVersion_match_from_str(a_s: *const awiroh_String) -> awiroh_Option<iroh_RelayProtocolVersion> {
    crate::rt::sync(|| {
        let a_s = unsafe { (unsafe { &*a_s }).as_str() }.to_owned();
        let r = iroh::RelayProtocolVersion::match_from_str(a_s.as_str());
        awiroh_Option::new((r).map(|x| iroh_RelayProtocolVersion_to(x)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayProtocolVersion_default() -> iroh_RelayProtocolVersion {
    crate::rt::sync(|| {
        let r = <iroh::RelayProtocolVersion as Default>::default();
        iroh_RelayProtocolVersion_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayProtocolVersion_to_string(this: iroh_RelayProtocolVersion) -> awiroh_String {
    crate::rt::sync(|| {
        let this = iroh_RelayProtocolVersion_from(&this);
        let r = (&this).to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayProtocolVersion_from_0(a_value: iroh_RelayProtocolVersion) -> iroh_RelayProtocolVersion {
    crate::rt::sync(|| {
        let a_value = iroh_RelayProtocolVersion_from(&a_value);
        let r = <iroh::RelayProtocolVersion as From<_>>::from(a_value);
        iroh_RelayProtocolVersion_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Dir_to_string(this: iroh_endpoint_Dir) -> awiroh_String {
    crate::rt::sync(|| {
        let this = iroh_endpoint_Dir_from(&this);
        let r = (&this).to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Side_is_client(this: iroh_endpoint_Side) -> bool {
    crate::rt::sync(|| {
        let this = iroh_endpoint_Side_from(&this);
        let r = this.is_client();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Side_is_server(this: iroh_endpoint_Side) -> bool {
    crate::rt::sync(|| {
        let this = iroh_endpoint_Side_from(&this);
        let r = this.is_server();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Side_from_0(a_value: iroh_endpoint_Side) -> iroh_endpoint_Side {
    crate::rt::sync(|| {
        let a_value = iroh_endpoint_Side_from(&a_value);
        let r = <iroh::endpoint::Side as From<_>>::from(a_value);
        iroh_endpoint_Side_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_TransportAddr_is_relay(this: *const iroh_TransportAddr) -> bool {
    crate::rt::sync(|| {
        let this = iroh_TransportAddr_from(unsafe { &*this });
        let r = (&this).is_relay();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_TransportAddr_is_ip(this: *const iroh_TransportAddr) -> bool {
    crate::rt::sync(|| {
        let this = iroh_TransportAddr_from(unsafe { &*this });
        let r = (&this).is_ip();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_TransportAddr_is_custom(this: *const iroh_TransportAddr) -> bool {
    crate::rt::sync(|| {
        let this = iroh_TransportAddr_from(unsafe { &*this });
        let r = (&this).is_custom();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_TransportAddr_to_string(this: *const iroh_TransportAddr) -> awiroh_String {
    crate::rt::sync(|| {
        let this = iroh_TransportAddr_from(unsafe { &*this });
        let r = (&this).to_string();
        awiroh_String::new(String::from(r))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RelayMode_relay_map(this: *const iroh_endpoint_RelayMode) -> awiroh_Box<iroh_RelayMap> {
    crate::rt::sync(|| {
        let this = iroh_endpoint_RelayMode_from(unsafe { &*this });
        let r = (&this).relay_map();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RelayMode_custom(a_map: *const awiroh_Vec<awiroh_Box<iroh_RelayUrl>>) -> iroh_endpoint_RelayMode {
    crate::rt::sync(|| {
        let a_map = unsafe { (unsafe { &*a_map }).as_slice() }.iter().map(|x| unsafe { (x).as_ref() }.clone()).collect::<Vec<_>>();
        let r = iroh::endpoint::RelayMode::custom(a_map);
        iroh_endpoint_RelayMode_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_IncomingAddr_from_0(a_value: *const iroh_endpoint_IncomingAddr) -> iroh_endpoint_IncomingAddr {
    crate::rt::sync(|| {
        let a_value = iroh_endpoint_IncomingAddr_from(unsafe { &*a_value });
        let r = <iroh::endpoint::IncomingAddr as From<_>>::from(a_value);
        iroh_endpoint_IncomingAddr_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_AfterHandshakeOutcome_accept() -> iroh_endpoint_AfterHandshakeOutcome {
    crate::rt::sync(|| {
        let r = iroh::endpoint::AfterHandshakeOutcome::accept();
        iroh_endpoint_AfterHandshakeOutcome_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_AfterHandshakeOutcome_reject(this: *const iroh_endpoint_AfterHandshakeOutcome, a_error_code: iroh_endpoint_VarInt, a_reason_ptr: *const u8, a_reason_len: usize) -> iroh_endpoint_AfterHandshakeOutcome {
    crate::rt::sync(|| {
        let this = iroh_endpoint_AfterHandshakeOutcome_from(unsafe { &*this });
        let a_error_code = iroh_endpoint_VarInt_from(&a_error_code);
        let a_reason = unsafe { slice_from_raw(a_reason_ptr, a_reason_len) };
        let r = (&this).reject(a_error_code, a_reason);
        iroh_endpoint_AfterHandshakeOutcome_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_WriteError_from_1(a_value: *mut iroh_endpoint_ClosedStream) -> iroh_endpoint_WriteError {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::endpoint::WriteError as From<_>>::from(a_value);
        iroh_endpoint_WriteError_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicConnectError_from_0(a_value: *mut iroh_endpoint_UnsupportedVersion) -> iroh_endpoint_QuicConnectError {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::endpoint::QuicConnectError as From<_>>::from(a_value);
        iroh_endpoint_QuicConnectError_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_AuthenticationError_from_1(a_value: *mut iroh_endpoint_RemoteEndpointIdError) -> iroh_endpoint_AuthenticationError {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::endpoint::AuthenticationError as From<_>>::from(a_value);
        iroh_endpoint_AuthenticationError_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ConnectWithOptsError_from_2(a_value: *const iroh_endpoint_QuicConnectError) -> iroh_endpoint_ConnectWithOptsError {
    crate::rt::sync(|| {
        let a_value = iroh_endpoint_QuicConnectError_from(unsafe { &*a_value });
        let r = <iroh::endpoint::ConnectWithOptsError as From<_>>::from(a_value);
        iroh_endpoint_ConnectWithOptsError_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_protocol_AcceptError_from_3(a_value: *mut iroh_endpoint_RemoteEndpointIdError) -> iroh_protocol_AcceptError {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::protocol::AcceptError as From<_>>::from(a_value);
        iroh_protocol_AcceptError_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_protocol_AcceptError_from_6(a_value: *mut iroh_endpoint_ClosedStream) -> iroh_protocol_AcceptError {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh::protocol::AcceptError as From<_>>::from(a_value);
        iroh_protocol_AcceptError_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_BuildError_from_1(a_value: *const iroh_services_RemoteError) -> iroh_services_BuildError {
    crate::rt::sync(|| {
        let a_value = iroh_services_RemoteError_from(unsafe { &*a_value });
        let r = <iroh_services::BuildError as From<_>>::from(a_value);
        iroh_services_BuildError_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_BuildError_from_6(a_value: *mut iroh_services_caps_OpenSshKeyError) -> iroh_services_BuildError {
    crate::rt::sync(|| {
        let a_value = unsafe { *Box::from_raw(a_value) };
        let r = <iroh_services::BuildError as From<_>>::from(a_value);
        iroh_services_BuildError_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_Error_from_3(a_value: *const iroh_services_RemoteError) -> iroh_services_Error {
    crate::rt::sync(|| {
        let a_value = iroh_services_RemoteError_from(unsafe { &*a_value });
        let r = <iroh_services::Error as From<_>>::from(a_value);
        iroh_services_Error_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_RemoteError_from_0(a_value: *const iroh_services_RemoteError) -> iroh_services_RemoteError {
    crate::rt::sync(|| {
        let a_value = iroh_services_RemoteError_from(unsafe { &*a_value });
        let r = <iroh_services::RemoteError as From<_>>::from(a_value);
        iroh_services_RemoteError_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_RemoteError_from_1(a_value: *const iroh_services_RemoteError) -> iroh_services_RemoteError {
    crate::rt::sync(|| {
        let a_value = iroh_services_RemoteError_from(unsafe { &*a_value });
        let r = <iroh_services::RemoteError as From<_>>::from(a_value);
        iroh_services_RemoteError_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_RemoteError_from_2(a_value: *const iroh_services_RemoteError) -> iroh_services_RemoteError {
    crate::rt::sync(|| {
        let a_value = iroh_services_RemoteError_from(unsafe { &*a_value });
        let r = <iroh_services::RemoteError as From<_>>::from(a_value);
        iroh_services_RemoteError_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_DynController_Controller_on_sent(this: *mut iroh_endpoint_DynController, a_now: std_time_Duration, a_bytes: u64, a_largest_pn: u64) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_bytes = *&a_bytes;
        let a_largest_pn = *&a_largest_pn;
        let this = unsafe { &mut *this };
        noq_proto::congestion::Controller::on_sent(&mut **this, a_now, a_bytes, a_largest_pn);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_DynController_Controller_on_packet_sent(this: *mut iroh_endpoint_DynController, a_now: std_time_Duration, a_bytes: u16, a_pn: u64) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_bytes = *&a_bytes;
        let a_pn = *&a_pn;
        let this = unsafe { &mut *this };
        noq_proto::congestion::Controller::on_packet_sent(&mut **this, a_now, a_bytes, a_pn);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_DynController_Controller_on_cwnd_limited(this: *mut iroh_endpoint_DynController) {
    crate::rt::sync(|| {
        let this = unsafe { &mut *this };
        noq_proto::congestion::Controller::on_cwnd_limited(&mut **this);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_DynController_Controller_on_ack(this: *mut iroh_endpoint_DynController, a_now: std_time_Duration, a_sent: std_time_Duration, a_bytes: u64, a_pn: u64, a_app_limited: bool, a_rtt: *const iroh_endpoint_RttEstimator) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_sent = instant_from_ffi(&a_sent);
        let a_bytes = *&a_bytes;
        let a_pn = *&a_pn;
        let a_app_limited = *&a_app_limited;
        let this = unsafe { &mut *this };
        let a_rtt = unsafe { &*a_rtt };
        noq_proto::congestion::Controller::on_ack(&mut **this, a_now, a_sent, a_bytes, a_pn, a_app_limited, a_rtt);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_DynController_Controller_on_end_acks(this: *mut iroh_endpoint_DynController, a_now: std_time_Duration, a_in_flight: u64, a_app_limited: bool, a_largest_packet_num_acked: awiroh_Option<u64>) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_in_flight = *&a_in_flight;
        let a_app_limited = *&a_app_limited;
        let a_largest_packet_num_acked = unsafe { (&a_largest_packet_num_acked).as_option() }.map(|x| *x);
        let this = unsafe { &mut *this };
        noq_proto::congestion::Controller::on_end_acks(&mut **this, a_now, a_in_flight, a_app_limited, a_largest_packet_num_acked);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_DynController_Controller_on_congestion_event(this: *mut iroh_endpoint_DynController, a_now: std_time_Duration, a_sent: std_time_Duration, a_is_persistent_congestion: bool, a_is_ecn: bool, a_lost_bytes: u64, a_largest_lost_pn: u64) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_sent = instant_from_ffi(&a_sent);
        let a_is_persistent_congestion = *&a_is_persistent_congestion;
        let a_is_ecn = *&a_is_ecn;
        let a_lost_bytes = *&a_lost_bytes;
        let a_largest_lost_pn = *&a_largest_lost_pn;
        let this = unsafe { &mut *this };
        noq_proto::congestion::Controller::on_congestion_event(&mut **this, a_now, a_sent, a_is_persistent_congestion, a_is_ecn, a_lost_bytes, a_largest_lost_pn);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_DynController_Controller_on_packet_lost(this: *mut iroh_endpoint_DynController, a_lost_bytes: u16, a_pn: u64, a_now: std_time_Duration) {
    crate::rt::sync(|| {
        let a_lost_bytes = *&a_lost_bytes;
        let a_pn = *&a_pn;
        let a_now = instant_from_ffi(&a_now);
        let this = unsafe { &mut *this };
        noq_proto::congestion::Controller::on_packet_lost(&mut **this, a_lost_bytes, a_pn, a_now);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_DynController_Controller_on_spurious_congestion_event(this: *mut iroh_endpoint_DynController) {
    crate::rt::sync(|| {
        let this = unsafe { &mut *this };
        noq_proto::congestion::Controller::on_spurious_congestion_event(&mut **this);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_DynController_Controller_on_mtu_update(this: *mut iroh_endpoint_DynController, a_new_mtu: u16) {
    crate::rt::sync(|| {
        let a_new_mtu = *&a_new_mtu;
        let this = unsafe { &mut *this };
        noq_proto::congestion::Controller::on_mtu_update(&mut **this, a_new_mtu);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_DynController_Controller_on_ack_frequency_update(this: *mut iroh_endpoint_DynController, a_ack_eliciting_threshold: u64, a_requested_max_ack_delay: std_time_Duration) {
    crate::rt::sync(|| {
        let a_ack_eliciting_threshold = *&a_ack_eliciting_threshold;
        let a_requested_max_ack_delay = duration_from_ffi(&a_requested_max_ack_delay);
        let this = unsafe { &mut *this };
        noq_proto::congestion::Controller::on_ack_frequency_update(&mut **this, a_ack_eliciting_threshold, a_requested_max_ack_delay);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_DynController_Controller_window(this: *const iroh_endpoint_DynController) -> u64 {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = noq_proto::congestion::Controller::window(&**this);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_DynController_Controller_metrics(this: *const iroh_endpoint_DynController) -> iroh_endpoint_ControllerMetrics {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = noq_proto::congestion::Controller::metrics(&**this);
        iroh_endpoint_ControllerMetrics_to(&r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_DynController_Controller_clone_box(this: *const iroh_endpoint_DynController) -> awiroh_Box<iroh_endpoint_DynController> {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = noq_proto::congestion::Controller::clone_box(&**this);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_DynController_Controller_initial_window(this: *const iroh_endpoint_DynController) -> u64 {
    crate::rt::sync(|| {
        let this = unsafe { &*this };
        let r = noq_proto::congestion::Controller::initial_window(&**this);
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_defaults_prod_default_relay_map() -> awiroh_Box<iroh_RelayMap> {
    crate::rt::sync(|| {
        let r = iroh::defaults::prod::default_relay_map();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_defaults_prod_default_na_east_relay() -> iroh_RelayConfig {
    crate::rt::sync(|| {
        let r = iroh::defaults::prod::default_na_east_relay();
        iroh_RelayConfig_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_defaults_prod_default_na_west_relay() -> iroh_RelayConfig {
    crate::rt::sync(|| {
        let r = iroh::defaults::prod::default_na_west_relay();
        iroh_RelayConfig_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_defaults_prod_default_eu_relay() -> iroh_RelayConfig {
    crate::rt::sync(|| {
        let r = iroh::defaults::prod::default_eu_relay();
        iroh_RelayConfig_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_defaults_prod_default_ap_relay() -> iroh_RelayConfig {
    crate::rt::sync(|| {
        let r = iroh::defaults::prod::default_ap_relay();
        iroh_RelayConfig_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_defaults_staging_default_relay_map() -> awiroh_Box<iroh_RelayMap> {
    crate::rt::sync(|| {
        let r = iroh::defaults::staging::default_relay_map();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_defaults_staging_default_na_east_relay() -> iroh_RelayConfig {
    crate::rt::sync(|| {
        let r = iroh::defaults::staging::default_na_east_relay();
        iroh_RelayConfig_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_defaults_staging_default_eu_relay() -> iroh_RelayConfig {
    crate::rt::sync(|| {
        let r = iroh::defaults::staging::default_eu_relay();
        iroh_RelayConfig_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_force_staging_infra() -> bool {
    crate::rt::sync(|| {
        let r = iroh::endpoint::force_staging_infra();
        r
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_default_relay_mode() -> iroh_endpoint_RelayMode {
    crate::rt::sync(|| {
        let r = iroh::endpoint::default_relay_mode();
        iroh_endpoint_RelayMode_to(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_caps_create_api_token_from_openssh_pem(a_pem: *const awiroh_String, a_local_id: iroh_PublicKey, a_max_age: std_time_Duration, a_capability: *mut iroh_services_caps_Caps) -> awiroh_Result<awiroh_Box<iroh_services_ApiToken>, awiroh_Box<iroh_services_caps_OpenSshKeyError>> {
    crate::rt::sync(|| {
        let a_pem = unsafe { (unsafe { &*a_pem }).as_str() }.to_owned();
        let a_local_id = iroh_PublicKey_from(&a_local_id);
        let a_max_age = duration_from_ffi(&a_max_age);
        let a_capability = unsafe { *Box::from_raw(a_capability) };
        let r = iroh_services::caps::create_api_token_from_openssh_pem(a_pem.as_str(), a_local_id, a_max_age, a_capability);
        awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| awiroh_Box::new(e)))
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_caps_create_grant_token(a_local_secret: *mut iroh_SecretKey, a_remote_id: iroh_PublicKey, a_max_age: std_time_Duration, a_capability: *mut iroh_services_caps_Caps) -> awiroh_Box<iroh_services_ApiToken> {
    crate::rt::sync(|| {
        let a_local_secret = unsafe { *Box::from_raw(a_local_secret) };
        let a_remote_id = iroh_PublicKey_from(&a_remote_id);
        let a_max_age = duration_from_ffi(&a_max_age);
        let a_capability = unsafe { *Box::from_raw(a_capability) };
        let r = iroh_services::caps::create_grant_token(a_local_secret, a_remote_id, a_max_age, a_capability);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_caps_create_api_token_from_secret_key(a_private_key: *mut iroh_SecretKey, a_local_id: iroh_PublicKey, a_max_age: std_time_Duration, a_capability: *mut iroh_services_caps_Caps) -> awiroh_Box<iroh_services_ApiToken> {
    crate::rt::sync(|| {
        let a_private_key = unsafe { *Box::from_raw(a_private_key) };
        let a_local_id = iroh_PublicKey_from(&a_local_id);
        let a_max_age = duration_from_ffi(&a_max_age);
        let a_capability = unsafe { *Box::from_raw(a_capability) };
        let r = iroh_services::caps::create_api_token_from_secret_key(a_private_key, a_local_id, a_max_age, a_capability);
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_net_diagnostics_checks_run_diagnostics(a_endpoint: *const iroh_endpoint_Endpoint, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let a_endpoint = unsafe { (*a_endpoint).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = iroh_services::net_diagnostics::checks::run_diagnostics(&a_endpoint).await;
            iroh_services_net_diagnostics_DiagnosticsReport_to(r)
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_preset() -> awiroh_Box<iroh_services_PresetBuilder> {
    crate::rt::sync(|| {
        let r = iroh_services::preset();
        awiroh_Box::new(r)
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_tls_CaTlsConfig_free(p: *mut iroh_tls_CaTlsConfig) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_dns_DnsAddressLookup_free(p: *mut iroh_address_lookup_dns_DnsAddressLookup) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_dns_DnsAddressLookupBuilder_free(p: *mut iroh_address_lookup_dns_DnsAddressLookupBuilder) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_memory_MemoryLookup_free(p: *mut iroh_address_lookup_memory_MemoryLookup) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrPublisherBuilder_free(p: *mut iroh_address_lookup_pkarr_PkarrPublisherBuilder) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrPublisher_free(p: *mut iroh_address_lookup_pkarr_PkarrPublisher) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrResolverBuilder_free(p: *mut iroh_address_lookup_pkarr_PkarrResolverBuilder) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrResolver_free(p: *mut iroh_address_lookup_pkarr_PkarrResolver) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrRelayClient_free(p: *mut iroh_address_lookup_pkarr_PkarrRelayClient) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_pkarr_PkarrRelayClientBuilder_free(p: *mut iroh_address_lookup_pkarr_PkarrRelayClientBuilder) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_Error_free(p: *mut iroh_address_lookup_Error) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_Item_free(p: *mut iroh_address_lookup_Item) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_AddressLookupServices_free(p: *mut iroh_address_lookup_AddressLookupServices) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_EndpointData_free(p: *mut iroh_endpoint_info_EndpointData) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_AddrFilter_free(p: *mut iroh_endpoint_info_AddrFilter) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_UserData_free(p: *mut iroh_endpoint_info_UserData) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_info_MaxLengthExceededError_free(p: *mut iroh_endpoint_info_MaxLengthExceededError) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Path_free(p: *mut iroh_endpoint_Path) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathEventStream_free(p: *mut iroh_endpoint_PathEventStream) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathList_free(p: *mut iroh_endpoint_PathList) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathListIter_free(p: *mut iroh_endpoint_PathListIter) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_PathListStream_free(p: *mut iroh_endpoint_PathListStream) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RemoteInfo_free(p: *mut iroh_endpoint_RemoteInfo) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_TransportAddrInfo_free(p: *mut iroh_endpoint_TransportAddrInfo) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_BindOpts_free(p: *mut iroh_endpoint_BindOpts) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Accept_free(p: *mut iroh_endpoint_Accept) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Accepting_free(p: *mut iroh_endpoint_Accepting) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connecting_free(p: *mut iroh_endpoint_Connecting) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Connection_free(p: *mut iroh_endpoint_Connection) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Incoming_free(p: *mut iroh_endpoint_Incoming) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RemoteEndpointIdError_free(p: *mut iroh_endpoint_RemoteEndpointIdError) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RetryError_free(p: *mut iroh_endpoint_RetryError) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_WeakConnectionHandle_free(p: *mut iroh_endpoint_WeakConnectionHandle) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_AcceptBi_free(p: *mut iroh_endpoint_AcceptBi) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_AcceptUni_free(p: *mut iroh_endpoint_AcceptUni) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_AckFrequencyConfig_free(p: *mut iroh_endpoint_AckFrequencyConfig) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ClosedStream_free(p: *mut iroh_endpoint_ClosedStream) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_CryptoError_free(p: *mut iroh_endpoint_CryptoError) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ExportKeyingMaterialError_free(p: *mut iroh_endpoint_ExportKeyingMaterialError) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_IncomingAlpns_free(p: *mut iroh_endpoint_IncomingAlpns) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_MtuDiscoveryConfig_free(p: *mut iroh_endpoint_MtuDiscoveryConfig) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_OpenBi_free(p: *mut iroh_endpoint_OpenBi) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_OpenUni_free(p: *mut iroh_endpoint_OpenUni) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfig_free(p: *mut iroh_endpoint_QuicTransportConfig) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_QuicTransportConfigBuilder_free(p: *mut iroh_endpoint_QuicTransportConfigBuilder) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ReadDatagram_free(p: *mut iroh_endpoint_ReadDatagram) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Stopped_free(p: *mut iroh_endpoint_Stopped) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ReadManyDatagrams_free(p: *mut iroh_endpoint_ReadManyDatagrams) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RecvStream_free(p: *mut iroh_endpoint_RecvStream) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RttEstimator_free(p: *mut iroh_endpoint_RttEstimator) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_SendDatagram_free(p: *mut iroh_endpoint_SendDatagram) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_SendStream_free(p: *mut iroh_endpoint_SendStream) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ServerConfig_free(p: *mut iroh_endpoint_ServerConfig) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ServerConfigBuilder_free(p: *mut iroh_endpoint_ServerConfigBuilder) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_TokenReuseError_free(p: *mut iroh_endpoint_TokenReuseError) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_TransportParameters_free(p: *mut iroh_endpoint_TransportParameters) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_UnorderedRecvStream_free(p: *mut iroh_endpoint_UnorderedRecvStream) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_UnsupportedVersion_free(p: *mut iroh_endpoint_UnsupportedVersion) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ValidationTokenConfig_free(p: *mut iroh_endpoint_ValidationTokenConfig) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_VarIntBoundsExceeded_free(p: *mut iroh_endpoint_VarIntBoundsExceeded) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Builder_free(p: *mut iroh_endpoint_Builder) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Endpoint_free(p: *mut iroh_endpoint_Endpoint) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_ConnectOptions_free(p: *mut iroh_endpoint_ConnectOptions) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_EndpointClosed_free(p: *mut iroh_endpoint_EndpointClosed) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_RelayStatus_free(p: *mut iroh_endpoint_RelayStatus) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_protocol_Router_free(p: *mut iroh_protocol_Router) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_protocol_RouterBuilder_free(p: *mut iroh_protocol_RouterBuilder) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_unstable_net_report_RelayLatencies_free(p: *mut iroh_unstable_net_report_RelayLatencies) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_StaggeredError_free(p: *mut iroh_dns_StaggeredError) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_Builder_free(p: *mut iroh_dns_Builder) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_NameserverConfig_free(p: *mut iroh_dns_NameserverConfig) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_DnsResolver_free(p: *mut iroh_dns_DnsResolver) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_dns_TxtRecordData_free(p: *mut iroh_dns_TxtRecordData) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_SecretKey_free(p: *mut iroh_SecretKey) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayUrl_free(p: *mut iroh_RelayUrl) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayUrlParseError_free(p: *mut iroh_RelayUrlParseError) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_SignatureError_free(p: *mut iroh_SignatureError) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_RelayMap_free(p: *mut iroh_RelayMap) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_CustomAddr_free(p: *mut iroh_CustomAddr) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_api_secret_ApiSecret_free(p: *mut iroh_services_api_secret_ApiSecret) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_caps_Caps_free(p: *mut iroh_services_caps_Caps) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_caps_OpenSshKeyError_free(p: *mut iroh_services_caps_OpenSshKeyError) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_ClientHost_free(p: *mut iroh_services_ClientHost) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_ApiToken_free(p: *mut iroh_services_ApiToken) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_Client_free(p: *mut iroh_services_Client) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_ClientBuilder_free(p: *mut iroh_services_ClientBuilder) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_IrohServicesPreset_free(p: *mut iroh_services_IrohServicesPreset) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_services_PresetBuilder_free(p: *mut iroh_services_PresetBuilder) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_CubicConfig_free(p: *mut iroh_endpoint_CubicConfig) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Cubic_free(p: *mut iroh_endpoint_Cubic) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewRenoConfig_free(p: *mut iroh_endpoint_NewRenoConfig) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_NewReno_free(p: *mut iroh_endpoint_NewReno) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3Config_free(p: *mut iroh_endpoint_Bbr3Config) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Bbr3_free(p: *mut iroh_endpoint_Bbr3) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_DynController_free(p: *mut iroh_endpoint_DynController) {
    crate::rt::sync(|| unsafe { drop(Box::from_raw(p)) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_protocol_ProtocolHandler_default_on_accepting(a_accepting: *mut iroh_endpoint_Accepting, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let a_accepting = unsafe { *Box::from_raw(a_accepting) };
        crate::rt::spawn(cb, user, async move {
            let r = <crate::traits::iroh_protocol_ProtocolHandler_Default as iroh::protocol::ProtocolHandler>::on_accepting(&crate::traits::iroh_protocol_ProtocolHandler_Default, a_accepting).await;
            awiroh_Result::new(r.map(|v| awiroh_Box::new(v)).map_err(|e| iroh_protocol_AcceptError_to(e)))
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_protocol_ProtocolHandler_default_shutdown(cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        crate::rt::spawn(cb, user, async move {
            let r = <crate::traits::iroh_protocol_ProtocolHandler_Default as iroh::protocol::ProtocolHandler>::shutdown(&crate::traits::iroh_protocol_ProtocolHandler_Default, ).await;
            let _ = r; awiroh_Unit::default()
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_EndpointHooks_default_before_connect(a__remote_addr: *const iroh_EndpointAddr, a__alpn_ptr: *const u8, a__alpn_len: usize, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let a__remote_addr = iroh_EndpointAddr_from(unsafe { &*a__remote_addr });
        let a__alpn_ptr = crate::rt::SendPtr(a__alpn_ptr as *mut u8);
        crate::rt::spawn(cb, user, async move {
            let a__alpn = unsafe { slice_from_raw(a__alpn_ptr.get(), a__alpn_len) };
            let r = <crate::traits::iroh_endpoint_EndpointHooks_Default as iroh::endpoint::EndpointHooks>::before_connect(&crate::traits::iroh_endpoint_EndpointHooks_Default, &a__remote_addr, a__alpn).await;
            iroh_endpoint_BeforeConnectOutcome_to(r)
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_EndpointHooks_default_after_handshake(a__conn: *const iroh_endpoint_Connection, cb: crate::rt::Callback, user: *mut std::ffi::c_void) -> *mut crate::rt::awiroh_Task {
    crate::rt::sync(|| {
        let a__conn = unsafe { (*a__conn).clone() };
        crate::rt::spawn(cb, user, async move {
            let r = <crate::traits::iroh_endpoint_EndpointHooks_Default as iroh::endpoint::EndpointHooks>::after_handshake(&crate::traits::iroh_endpoint_EndpointHooks_Default, &a__conn).await;
            iroh_endpoint_AfterHandshakeOutcome_to(r)
        })
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_AddressLookup_default_publish(a__data: *const iroh_endpoint_info_EndpointData) {
    crate::rt::sync(|| {
        let a__data = unsafe { &*a__data };
        <crate::traits::iroh_address_lookup_AddressLookup_Default as iroh::address_lookup::AddressLookup>::publish(&crate::traits::iroh_address_lookup_AddressLookup_Default, a__data);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_address_lookup_AddressLookup_default_resolve(a__endpoint_id: iroh_PublicKey) -> awiroh_Box<crate::traits::awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr> {
    crate::rt::sync(|| {
        let a__endpoint_id = iroh_PublicKey_from(&a__endpoint_id);
        let r = <crate::traits::iroh_address_lookup_AddressLookup_Default as iroh::address_lookup::AddressLookup>::resolve(&crate::traits::iroh_address_lookup_AddressLookup_Default, a__endpoint_id);
        match r { Some(x) => awiroh_Box::new(crate::traits::awiroh_RStream_awiroh_Result_iroh_address_lookup_Item_ptr_iroh_address_lookup_Error_ptr(Box::pin(x))), None => awiroh_Box::null() }
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Controller_default_on_sent(a_now: std_time_Duration, a_bytes: u64, a_largest_pn: u64) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_bytes = *&a_bytes;
        let a_largest_pn = *&a_largest_pn;
        <crate::traits::iroh_endpoint_Controller_Default as iroh::endpoint::Controller>::on_sent(&mut crate::traits::iroh_endpoint_Controller_Default, a_now, a_bytes, a_largest_pn);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Controller_default_on_packet_sent(a_now: std_time_Duration, a_bytes: u16, a_pn: u64) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_bytes = *&a_bytes;
        let a_pn = *&a_pn;
        <crate::traits::iroh_endpoint_Controller_Default as iroh::endpoint::Controller>::on_packet_sent(&mut crate::traits::iroh_endpoint_Controller_Default, a_now, a_bytes, a_pn);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Controller_default_on_cwnd_limited() {
    crate::rt::sync(|| {
        <crate::traits::iroh_endpoint_Controller_Default as iroh::endpoint::Controller>::on_cwnd_limited(&mut crate::traits::iroh_endpoint_Controller_Default, );
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Controller_default_on_ack(a_now: std_time_Duration, a_sent: std_time_Duration, a_bytes: u64, a_pn: u64, a_app_limited: bool, a_rtt: *const iroh_endpoint_RttEstimator) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_sent = instant_from_ffi(&a_sent);
        let a_bytes = *&a_bytes;
        let a_pn = *&a_pn;
        let a_app_limited = *&a_app_limited;
        let a_rtt = unsafe { &*a_rtt };
        <crate::traits::iroh_endpoint_Controller_Default as iroh::endpoint::Controller>::on_ack(&mut crate::traits::iroh_endpoint_Controller_Default, a_now, a_sent, a_bytes, a_pn, a_app_limited, a_rtt);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Controller_default_on_end_acks(a_now: std_time_Duration, a_in_flight: u64, a_app_limited: bool, a_largest_packet_num_acked: awiroh_Option<u64>) {
    crate::rt::sync(|| {
        let a_now = instant_from_ffi(&a_now);
        let a_in_flight = *&a_in_flight;
        let a_app_limited = *&a_app_limited;
        let a_largest_packet_num_acked = unsafe { (&a_largest_packet_num_acked).as_option() }.map(|x| *x);
        <crate::traits::iroh_endpoint_Controller_Default as iroh::endpoint::Controller>::on_end_acks(&mut crate::traits::iroh_endpoint_Controller_Default, a_now, a_in_flight, a_app_limited, a_largest_packet_num_acked);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Controller_default_on_packet_lost(a_lost_bytes: u16, a_pn: u64, a_now: std_time_Duration) {
    crate::rt::sync(|| {
        let a_lost_bytes = *&a_lost_bytes;
        let a_pn = *&a_pn;
        let a_now = instant_from_ffi(&a_now);
        <crate::traits::iroh_endpoint_Controller_Default as iroh::endpoint::Controller>::on_packet_lost(&mut crate::traits::iroh_endpoint_Controller_Default, a_lost_bytes, a_pn, a_now);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Controller_default_on_spurious_congestion_event() {
    crate::rt::sync(|| {
        <crate::traits::iroh_endpoint_Controller_Default as iroh::endpoint::Controller>::on_spurious_congestion_event(&mut crate::traits::iroh_endpoint_Controller_Default, );
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn iroh_endpoint_Controller_default_on_ack_frequency_update(a_ack_eliciting_threshold: u64, a_requested_max_ack_delay: std_time_Duration) {
    crate::rt::sync(|| {
        let a_ack_eliciting_threshold = *&a_ack_eliciting_threshold;
        let a_requested_max_ack_delay = duration_from_ffi(&a_requested_max_ack_delay);
        <crate::traits::iroh_endpoint_Controller_Default as iroh::endpoint::Controller>::on_ack_frequency_update(&mut crate::traits::iroh_endpoint_Controller_Default, a_ack_eliciting_threshold, a_requested_max_ack_delay);
    })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Option_iroh_endpoint_info_EndpointInfo(p: *mut awiroh_Option<iroh_endpoint_info_EndpointInfo>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_String(p: *mut awiroh_String) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_iroh_endpoint_info_EndpointInfo(p: *mut iroh_endpoint_info_EndpointInfo) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_iroh_EndpointAddr(p: *mut iroh_EndpointAddr) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Vec_iroh_RelayUrl_ptr(p: *mut awiroh_Vec<awiroh_Box<iroh_RelayUrl>>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Vec_std_net_SocketAddr(p: *mut awiroh_Vec<std_net_SocketAddr>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Vec_iroh_TransportAddr(p: *mut awiroh_Vec<iroh_TransportAddr>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_iroh_endpoint_info_UserData_ptr_iroh_endpoint_info_MaxLengthExceededError_ptr(p: *mut awiroh_Result<awiroh_Box<iroh_endpoint_info_UserData>, awiroh_Box<iroh_endpoint_info_MaxLengthExceededError>>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_iroh_TransportAddr(p: *mut iroh_TransportAddr) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_iroh_endpoint_LocalTransportAddr(p: *mut iroh_endpoint_LocalTransportAddr) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Vec_iroh_endpoint_TransportAddrInfo_ptr(p: *mut awiroh_Vec<awiroh_Box<iroh_endpoint_TransportAddrInfo>>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_iroh_endpoint_IncomingAddr(p: *mut iroh_endpoint_IncomingAddr) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Option_iroh_endpoint_ConnectionError(p: *mut awiroh_Option<iroh_endpoint_ConnectionError>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_awiroh_Unit_iroh_endpoint_SendDatagramError(p: *mut awiroh_Result<awiroh_Unit, iroh_endpoint_SendDatagramError>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_nuint_iroh_endpoint_SendDatagramError(p: *mut awiroh_Result<usize, iroh_endpoint_SendDatagramError>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_awiroh_Unit_iroh_endpoint_ExportKeyingMaterialError_ptr(p: *mut awiroh_Result<awiroh_Unit, awiroh_Box<iroh_endpoint_ExportKeyingMaterialError>>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Vec_byte(p: *mut awiroh_Vec<u8>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_iroh_endpoint_Accepting_ptr_iroh_endpoint_ConnectionError(p: *mut awiroh_Result<awiroh_Box<iroh_endpoint_Accepting>, iroh_endpoint_ConnectionError>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_awiroh_Unit_iroh_endpoint_RetryError_ptr(p: *mut awiroh_Result<awiroh_Unit, awiroh_Box<iroh_endpoint_RetryError>>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_awiroh_Unit_iroh_endpoint_ClosedStream_ptr(p: *mut awiroh_Result<awiroh_Unit, awiroh_Box<iroh_endpoint_ClosedStream>>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_ulong_iroh_endpoint_ClosedStream_ptr(p: *mut awiroh_Result<u64, awiroh_Box<iroh_endpoint_ClosedStream>>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_int_iroh_endpoint_ClosedStream_ptr(p: *mut awiroh_Result<i32, awiroh_Box<iroh_endpoint_ClosedStream>>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_bool_iroh_endpoint_ClosedStream_ptr(p: *mut awiroh_Result<bool, awiroh_Box<iroh_endpoint_ClosedStream>>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_iroh_endpoint_Builder_ptr_iroh_endpoint_InvalidSocketAddr(p: *mut awiroh_Result<awiroh_Box<iroh_endpoint_Builder>, iroh_endpoint_InvalidSocketAddr>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_iroh_dns_DnsResolver_ptr_iroh_endpoint_EndpointError(p: *mut awiroh_Result<awiroh_Box<iroh_dns_DnsResolver>, iroh_endpoint_EndpointError>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_iroh_address_lookup_AddressLookupServices_ptr_iroh_endpoint_EndpointError(p: *mut awiroh_Result<awiroh_Box<iroh_address_lookup_AddressLookupServices>, iroh_endpoint_EndpointError>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Option_awiroh_String(p: *mut awiroh_Option<awiroh_String>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Vec_awiroh_Tuple3_iroh_unstable_net_report_Probe_iroh_RelayUrl_ptr_std_time_Duration(p: *mut awiroh_Vec<awiroh_Tuple3<iroh_unstable_net_report_Probe, awiroh_Box<iroh_RelayUrl>, std_time_Duration>>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Vec_awiroh_Vec_byte(p: *mut awiroh_Vec<awiroh_Vec<u8>>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_iroh_SecretKey_ptr_iroh_KeyParsingError(p: *mut awiroh_Result<awiroh_Box<iroh_SecretKey>, iroh_KeyParsingError>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_iroh_RelayUrl_ptr_iroh_RelayUrlParseError_ptr(p: *mut awiroh_Result<awiroh_Box<iroh_RelayUrl>, awiroh_Box<iroh_RelayUrlParseError>>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_iroh_RelayMap_ptr_iroh_RelayUrlParseError_ptr(p: *mut awiroh_Result<awiroh_Box<iroh_RelayMap>, awiroh_Box<iroh_RelayUrlParseError>>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Option_iroh_RelayConfig(p: *mut awiroh_Option<iroh_RelayConfig>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_iroh_CustomAddr_ptr_awiroh_String(p: *mut awiroh_Result<awiroh_Box<iroh_CustomAddr>, awiroh_String>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_iroh_services_api_secret_FromEnvError(p: *mut awiroh_Result<awiroh_Box<iroh_services_api_secret_ApiSecret>, iroh_services_api_secret_FromEnvError>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_awiroh_String(p: *mut awiroh_Result<awiroh_Box<iroh_services_api_secret_ApiSecret>, awiroh_String>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError(p: *mut awiroh_Result<awiroh_Box<iroh_services_ClientBuilder>, iroh_services_BuildError>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_iroh_services_PresetBuilder_ptr_iroh_services_PresetError(p: *mut awiroh_Result<awiroh_Box<iroh_services_PresetBuilder>, iroh_services_PresetError>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_iroh_services_IrohServicesPreset_ptr_iroh_services_PresetError(p: *mut awiroh_Result<awiroh_Box<iroh_services_IrohServicesPreset>, iroh_services_PresetError>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_iroh_RelayConfig(p: *mut iroh_RelayConfig) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Vec_awiroh_String(p: *mut awiroh_Vec<awiroh_String>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_iroh_endpoint_TransportError(p: *mut iroh_endpoint_TransportError) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_iroh_unstable_net_report_NetReport(p: *mut iroh_unstable_net_report_NetReport) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_iroh_address_lookup_ServiceLabels(p: *mut iroh_address_lookup_ServiceLabels) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_iroh_PublicKey_iroh_KeyParsingError(p: *mut awiroh_Result<iroh_PublicKey, iroh_KeyParsingError>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_awiroh_Unit_iroh_SignatureError_ptr(p: *mut awiroh_Result<awiroh_Unit, awiroh_Box<iroh_SignatureError>>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_iroh_endpoint_VarInt_iroh_endpoint_VarIntBoundsExceeded_ptr(p: *mut awiroh_Result<iroh_endpoint_VarInt, awiroh_Box<iroh_endpoint_VarIntBoundsExceeded>>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_iroh_endpoint_IdleTimeout_iroh_endpoint_VarIntBoundsExceeded_ptr(p: *mut awiroh_Result<iroh_endpoint_IdleTimeout, awiroh_Box<iroh_endpoint_VarIntBoundsExceeded>>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Vec_iroh_RelayProtocolVersion(p: *mut awiroh_Vec<iroh_RelayProtocolVersion>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_iroh_endpoint_RelayMode(p: *mut iroh_endpoint_RelayMode) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_iroh_endpoint_AfterHandshakeOutcome(p: *mut iroh_endpoint_AfterHandshakeOutcome) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_iroh_endpoint_WriteError(p: *mut iroh_endpoint_WriteError) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_iroh_endpoint_QuicConnectError(p: *mut iroh_endpoint_QuicConnectError) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_iroh_endpoint_AuthenticationError(p: *mut iroh_endpoint_AuthenticationError) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_iroh_endpoint_ConnectWithOptsError(p: *mut iroh_endpoint_ConnectWithOptsError) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_iroh_protocol_AcceptError(p: *mut iroh_protocol_AcceptError) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_iroh_services_BuildError(p: *mut iroh_services_BuildError) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_iroh_services_Error(p: *mut iroh_services_Error) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_iroh_services_RemoteError(p: *mut iroh_services_RemoteError) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Result_iroh_services_ApiToken_ptr_iroh_services_caps_OpenSshKeyError_ptr(p: *mut awiroh_Result<awiroh_Box<iroh_services_ApiToken>, awiroh_Box<iroh_services_caps_OpenSshKeyError>>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Vec_iroh_endpoint_RelayStatus_ptr(p: *mut awiroh_Vec<awiroh_Box<iroh_endpoint_RelayStatus>>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}

#[unsafe(no_mangle)]
pub unsafe extern "C" fn awiroh_drop_awiroh_Option_iroh_unstable_net_report_NetReport(p: *mut awiroh_Option<iroh_unstable_net_report_NetReport>) {
    crate::rt::sync(|| unsafe { std::ptr::drop_in_place(p) })
}
