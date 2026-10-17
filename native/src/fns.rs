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

