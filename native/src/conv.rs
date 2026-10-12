#![allow(non_snake_case)]
#![allow(unused_unsafe)]
#![allow(unused_variables)]
#![allow(unused_parens)]
#![allow(deprecated)]
#![allow(unreachable_code)]
#![allow(clippy::all)]

use crate::ffi::*;
use crate::types::*;

pub fn iroh_EndpointAddr_to(v: iroh::EndpointAddr) -> iroh_EndpointAddr {
    iroh_EndpointAddr {
        id: iroh_PublicKey_to(v.id),
        addrs: awiroh_Vec::new((v.addrs).into_iter().map(|x| iroh_TransportAddr_to(x)).collect()),
    }
}

pub fn iroh_EndpointAddr_from(v: &iroh_EndpointAddr) -> iroh::EndpointAddr {
    iroh::EndpointAddr::from_parts(iroh_PublicKey_from(&v.id), unsafe { (&v.addrs).as_slice() }.iter().map(|x| iroh_TransportAddr_from(x)).collect::<std::collections::BTreeSet<_>>())
}

pub fn iroh_RelayConfig_to(v: iroh::RelayConfig) -> iroh_RelayConfig {
    iroh_RelayConfig {
        url: awiroh_Box::new(v.url),
        quic: awiroh_Option::new((v.quic).map(|x| iroh_RelayQuicConfig_to(x))),
        auth_token: awiroh_Option::new((v.auth_token).map(|x| awiroh_String::new(String::from(x)))),
    }
}

pub fn iroh_RelayQuicConfig_to(v: iroh_relay::RelayQuicConfig) -> iroh_RelayQuicConfig {
    iroh_RelayQuicConfig {
        port: v.port,
    }
}

pub fn iroh_RelayQuicConfig_from(v: &iroh_RelayQuicConfig) -> iroh_relay::RelayQuicConfig {
    let mut r = <iroh_relay::RelayQuicConfig as Default>::default();
    r.port = *&v.port;
    r
}

pub fn iroh_endpoint_info_EndpointInfo_to(v: iroh::endpoint_info::EndpointInfo) -> iroh_endpoint_info_EndpointInfo {
    iroh_endpoint_info_EndpointInfo {
        endpoint_id: iroh_PublicKey_to(v.endpoint_id),
        data: awiroh_Box::new(v.data),
    }
}

pub fn iroh_endpoint_info_EndpointInfo_from(v: &iroh_endpoint_info_EndpointInfo) -> iroh::endpoint_info::EndpointInfo {
    iroh::endpoint_info::EndpointInfo {
        endpoint_id: iroh_PublicKey_from(&v.endpoint_id),
        data: unsafe { (&v.data).as_ref() }.clone(),
    }
}

pub fn iroh_endpoint_DirectAddr_to(v: iroh::endpoint::DirectAddr) -> iroh_endpoint_DirectAddr {
    iroh_endpoint_DirectAddr {
        addr: socket_addr_to_ffi(v.addr),
        typ: iroh_endpoint_DirectAddrType_to(v.typ),
    }
}

pub fn iroh_endpoint_DirectAddr_from(v: &iroh_endpoint_DirectAddr) -> iroh::endpoint::DirectAddr {
    iroh::endpoint::DirectAddr {
        addr: socket_addr_from_ffi(&v.addr),
        typ: iroh_endpoint_DirectAddrType_from(&v.typ),
    }
}

pub fn iroh_endpoint_NetReportConfig_to(v: iroh::endpoint::NetReportConfig) -> iroh_endpoint_NetReportConfig {
    iroh_endpoint_NetReportConfig {
        https_probes: v.https_probes,
        captive_portal_check: v.captive_portal_check,
    }
}

pub fn iroh_endpoint_NetReportConfig_from(v: &iroh_endpoint_NetReportConfig) -> iroh::endpoint::NetReportConfig {
    let mut r = <iroh::endpoint::NetReportConfig as Default>::default();
    r.https_probes = *&v.https_probes;
    r.captive_portal_check = *&v.captive_portal_check;
    r
}

pub fn iroh_endpoint_ApplicationClose_to(v: iroh::endpoint::ApplicationClose) -> iroh_endpoint_ApplicationClose {
    iroh_endpoint_ApplicationClose {
        error_code: iroh_endpoint_VarInt_to(v.error_code),
        reason: awiroh_Vec::new(Vec::from(v.reason)),
    }
}

pub fn iroh_endpoint_ApplicationClose_from(v: &iroh_endpoint_ApplicationClose) -> iroh::endpoint::ApplicationClose {
    iroh::endpoint::ApplicationClose {
        error_code: iroh_endpoint_VarInt_from(&v.error_code),
        reason: bytes::Bytes::copy_from_slice(unsafe { (&v.reason).as_slice() }),
    }
}

pub fn iroh_endpoint_Chunk_to(v: &iroh::endpoint::Chunk) -> iroh_endpoint_Chunk {
    iroh_endpoint_Chunk {
        offset: v.offset,
        bytes: awiroh_Vec::new(Vec::from(v.bytes.clone())),
    }
}

pub fn iroh_endpoint_Chunk_from(v: &iroh_endpoint_Chunk) -> iroh::endpoint::Chunk {
    iroh::endpoint::Chunk {
        offset: *&v.offset,
        bytes: bytes::Bytes::copy_from_slice(unsafe { (&v.bytes).as_slice() }),
    }
}

pub fn iroh_endpoint_Closed_to(v: iroh::endpoint::Closed) -> iroh_endpoint_Closed {
    iroh_endpoint_Closed {
        reason: iroh_endpoint_ConnectionError_to(v.reason),
        stats: iroh_endpoint_ConnectionStats_to(v.stats),
        path_stats: awiroh_Vec::new((v.path_stats).into_iter().map(|x| { let (t0, t1) = x; awiroh_Tuple2 { _0: iroh_endpoint_PathId_to(t0), _1: iroh_endpoint_PathStats_to(t1) } }).collect()),
    }
}

pub fn iroh_endpoint_ConnectionClose_to(v: iroh::endpoint::ConnectionClose) -> iroh_endpoint_ConnectionClose {
    iroh_endpoint_ConnectionClose {
        error_code: iroh_endpoint_TransportErrorCode_to(v.error_code),
        frame_type: iroh_endpoint_MaybeFrame_to(v.frame_type),
        reason: awiroh_Vec::new(Vec::from(v.reason)),
    }
}

pub fn iroh_endpoint_ConnectionStats_to(v: iroh::endpoint::ConnectionStats) -> iroh_endpoint_ConnectionStats {
    iroh_endpoint_ConnectionStats {
        udp_tx: iroh_endpoint_UdpStats_to(v.udp_tx),
        udp_rx: iroh_endpoint_UdpStats_to(v.udp_rx),
        frame_tx: iroh_endpoint_FrameStats_to(v.frame_tx),
        frame_rx: iroh_endpoint_FrameStats_to(v.frame_rx),
        sent_packets: v.sent_packets,
        sent_bytes: v.sent_bytes,
        lost_packets: v.lost_packets,
        lost_bytes: v.lost_bytes,
    }
}

pub fn iroh_endpoint_ConnectionStats_from(v: &iroh_endpoint_ConnectionStats) -> iroh::endpoint::ConnectionStats {
    let mut r = <iroh::endpoint::ConnectionStats as Default>::default();
    r.udp_tx = iroh_endpoint_UdpStats_from(&v.udp_tx);
    r.udp_rx = iroh_endpoint_UdpStats_from(&v.udp_rx);
    r.frame_tx = iroh_endpoint_FrameStats_from(&v.frame_tx);
    r.frame_rx = iroh_endpoint_FrameStats_from(&v.frame_rx);
    r.sent_packets = *&v.sent_packets;
    r.sent_bytes = *&v.sent_bytes;
    r.lost_packets = *&v.lost_packets;
    r.lost_bytes = *&v.lost_bytes;
    r
}

pub fn iroh_endpoint_ControllerMetrics_to(v: &iroh::endpoint::ControllerMetrics) -> iroh_endpoint_ControllerMetrics {
    iroh_endpoint_ControllerMetrics {
        congestion_window: v.congestion_window,
        ssthresh: awiroh_Option::new((v.ssthresh).map(|x| x)),
        pacing_rate: awiroh_Option::new((v.pacing_rate).map(|x| x)),
        send_quantum: awiroh_Option::new((v.send_quantum).map(|x| x)),
        bandwidth_estimate: awiroh_Option::new((v.bandwidth_estimate).map(|x| x)),
    }
}

pub fn iroh_endpoint_ControllerMetrics_from(v: &iroh_endpoint_ControllerMetrics) -> iroh::endpoint::ControllerMetrics {
    let mut r = <iroh::endpoint::ControllerMetrics as Default>::default();
    r.congestion_window = *&v.congestion_window;
    r.ssthresh = unsafe { (&v.ssthresh).as_option() }.map(|x| *x);
    r.pacing_rate = unsafe { (&v.pacing_rate).as_option() }.map(|x| *x);
    r.send_quantum = unsafe { (&v.send_quantum).as_option() }.map(|x| *x);
    r.bandwidth_estimate = unsafe { (&v.bandwidth_estimate).as_option() }.map(|x| *x);
    r
}

