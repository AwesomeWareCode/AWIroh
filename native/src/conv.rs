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

pub fn iroh_endpoint_FrameStats_to(v: iroh::endpoint::FrameStats) -> iroh_endpoint_FrameStats {
    iroh_endpoint_FrameStats {
        acks: v.acks,
        path_acks: v.path_acks,
        ack_frequency: v.ack_frequency,
        crypto: v.crypto,
        connection_close: v.connection_close,
        data_blocked: v.data_blocked,
        datagram: v.datagram,
        handshake_done: v.handshake_done,
        immediate_ack: v.immediate_ack,
        max_data: v.max_data,
        max_stream_data: v.max_stream_data,
        max_streams_bidi: v.max_streams_bidi,
        max_streams_uni: v.max_streams_uni,
        new_connection_id: v.new_connection_id,
        path_new_connection_id: v.path_new_connection_id,
        new_token: v.new_token,
        path_challenge: v.path_challenge,
        path_response: v.path_response,
        ping: v.ping,
        reset_stream: v.reset_stream,
        retire_connection_id: v.retire_connection_id,
        path_retire_connection_id: v.path_retire_connection_id,
        stream_data_blocked: v.stream_data_blocked,
        streams_blocked_bidi: v.streams_blocked_bidi,
        streams_blocked_uni: v.streams_blocked_uni,
        stop_sending: v.stop_sending,
        stream: v.stream,
        observed_addr: v.observed_addr,
        path_abandon: v.path_abandon,
        path_status_available: v.path_status_available,
        path_status_backup: v.path_status_backup,
        max_path_id: v.max_path_id,
        paths_blocked: v.paths_blocked,
        path_cids_blocked: v.path_cids_blocked,
        add_address: v.add_address,
        reach_out: v.reach_out,
        remove_address: v.remove_address,
    }
}

pub fn iroh_endpoint_FrameStats_from(v: &iroh_endpoint_FrameStats) -> iroh::endpoint::FrameStats {
    let mut r = <iroh::endpoint::FrameStats as Default>::default();
    r.acks = *&v.acks;
    r.path_acks = *&v.path_acks;
    r.ack_frequency = *&v.ack_frequency;
    r.crypto = *&v.crypto;
    r.connection_close = *&v.connection_close;
    r.data_blocked = *&v.data_blocked;
    r.datagram = *&v.datagram;
    r.handshake_done = *&v.handshake_done;
    r.immediate_ack = *&v.immediate_ack;
    r.max_data = *&v.max_data;
    r.max_stream_data = *&v.max_stream_data;
    r.max_streams_bidi = *&v.max_streams_bidi;
    r.max_streams_uni = *&v.max_streams_uni;
    r.new_connection_id = *&v.new_connection_id;
    r.path_new_connection_id = *&v.path_new_connection_id;
    r.new_token = *&v.new_token;
    r.path_challenge = *&v.path_challenge;
    r.path_response = *&v.path_response;
    r.ping = *&v.ping;
    r.reset_stream = *&v.reset_stream;
    r.retire_connection_id = *&v.retire_connection_id;
    r.path_retire_connection_id = *&v.path_retire_connection_id;
    r.stream_data_blocked = *&v.stream_data_blocked;
    r.streams_blocked_bidi = *&v.streams_blocked_bidi;
    r.streams_blocked_uni = *&v.streams_blocked_uni;
    r.stop_sending = *&v.stop_sending;
    r.stream = *&v.stream;
    r.observed_addr = *&v.observed_addr;
    r.path_abandon = *&v.path_abandon;
    r.path_status_available = *&v.path_status_available;
    r.path_status_backup = *&v.path_status_backup;
    r.max_path_id = *&v.max_path_id;
    r.paths_blocked = *&v.paths_blocked;
    r.path_cids_blocked = *&v.path_cids_blocked;
    r.add_address = *&v.add_address;
    r.reach_out = *&v.reach_out;
    r.remove_address = *&v.remove_address;
    r
}

pub fn iroh_endpoint_PathStats_to(v: iroh::endpoint::PathStats) -> iroh_endpoint_PathStats {
    iroh_endpoint_PathStats {
        rtt: duration_to_ffi(v.rtt),
        udp_tx: iroh_endpoint_UdpStats_to(v.udp_tx),
        udp_rx: iroh_endpoint_UdpStats_to(v.udp_rx),
        frame_tx: iroh_endpoint_FrameStats_to(v.frame_tx),
        frame_rx: iroh_endpoint_FrameStats_to(v.frame_rx),
        cwnd: v.cwnd,
        bandwidth_estimate: awiroh_Option::new((v.bandwidth_estimate).map(|x| x)),
        congestion_events: v.congestion_events,
        spurious_congestion_events: v.spurious_congestion_events,
        sent_packets: v.sent_packets,
        sent_bytes: v.sent_bytes,
        lost_packets: v.lost_packets,
        lost_bytes: v.lost_bytes,
        sent_plpmtud_probes: v.sent_plpmtud_probes,
        lost_plpmtud_probes: v.lost_plpmtud_probes,
        black_holes_detected: v.black_holes_detected,
        current_mtu: v.current_mtu,
    }
}

pub fn iroh_endpoint_PathStats_from(v: &iroh_endpoint_PathStats) -> iroh::endpoint::PathStats {
    let mut r = <iroh::endpoint::PathStats as Default>::default();
    r.rtt = duration_from_ffi(&v.rtt);
    r.udp_tx = iroh_endpoint_UdpStats_from(&v.udp_tx);
    r.udp_rx = iroh_endpoint_UdpStats_from(&v.udp_rx);
    r.frame_tx = iroh_endpoint_FrameStats_from(&v.frame_tx);
    r.frame_rx = iroh_endpoint_FrameStats_from(&v.frame_rx);
    r.cwnd = *&v.cwnd;
    r.bandwidth_estimate = unsafe { (&v.bandwidth_estimate).as_option() }.map(|x| *x);
    r.congestion_events = *&v.congestion_events;
    r.spurious_congestion_events = *&v.spurious_congestion_events;
    r.sent_packets = *&v.sent_packets;
    r.sent_bytes = *&v.sent_bytes;
    r.lost_packets = *&v.lost_packets;
    r.lost_bytes = *&v.lost_bytes;
    r.sent_plpmtud_probes = *&v.sent_plpmtud_probes;
    r.lost_plpmtud_probes = *&v.lost_plpmtud_probes;
    r.black_holes_detected = *&v.black_holes_detected;
    r.current_mtu = *&v.current_mtu;
    r
}

pub fn iroh_endpoint_UdpStats_to(v: iroh::endpoint::UdpStats) -> iroh_endpoint_UdpStats {
    iroh_endpoint_UdpStats {
        datagrams: v.datagrams,
        bytes: v.bytes,
        ios: v.ios,
    }
}

pub fn iroh_endpoint_UdpStats_from(v: &iroh_endpoint_UdpStats) -> iroh::endpoint::UdpStats {
    let mut r = <iroh::endpoint::UdpStats as Default>::default();
    r.datagrams = *&v.datagrams;
    r.bytes = *&v.bytes;
    r.ios = *&v.ios;
    r
}

pub fn iroh_endpoint_TransportError_to(v: iroh::endpoint::TransportError) -> iroh_endpoint_TransportError {
    iroh_endpoint_TransportError {
        code: iroh_endpoint_TransportErrorCode_to(v.code),
        frame: iroh_endpoint_MaybeFrame_to(v.frame),
        reason: awiroh_String::new(String::from(v.reason)),
        crypto: awiroh_Option::new((v.crypto).map(|x| awiroh_String::new((x).to_string()))),
    }
}

pub fn iroh_unstable_net_report_NetReport_to(v: iroh::unstable_net_report::NetReport) -> iroh_unstable_net_report_NetReport {
    iroh_unstable_net_report_NetReport {
        udp_v4: v.udp_v4,
        udp_v6: v.udp_v6,
        mapping_varies_by_dest_ipv4: awiroh_Option::new((v.mapping_varies_by_dest_ipv4).map(|x| x)),
        mapping_varies_by_dest_ipv6: awiroh_Option::new((v.mapping_varies_by_dest_ipv6).map(|x| x)),
        preferred_relay: match v.preferred_relay { Some(x) => awiroh_Box::new(x), None => awiroh_Box::null() },
        relay_latency: awiroh_Box::new(v.relay_latency),
        global_v4: awiroh_Option::new((v.global_v4).map(|x| socket_addr_v4_to_ffi(x))),
        global_v6: awiroh_Option::new((v.global_v6).map(|x| socket_addr_v6_to_ffi(x))),
        captive_portal: awiroh_Option::new((v.captive_portal).map(|x| x)),
    }
}

pub fn iroh_unstable_net_report_NetReport_from(v: &iroh_unstable_net_report_NetReport) -> iroh::unstable_net_report::NetReport {
    let mut r = <iroh::unstable_net_report::NetReport as Default>::default();
    r.udp_v4 = *&v.udp_v4;
    r.udp_v6 = *&v.udp_v6;
    r.mapping_varies_by_dest_ipv4 = unsafe { (&v.mapping_varies_by_dest_ipv4).as_option() }.map(|x| *x);
    r.mapping_varies_by_dest_ipv6 = unsafe { (&v.mapping_varies_by_dest_ipv6).as_option() }.map(|x| *x);
    r.preferred_relay = if (&v.preferred_relay).is_null() { None } else { Some(unsafe { (&v.preferred_relay).as_ref() }.clone()) };
    r.relay_latency = unsafe { (&v.relay_latency).as_ref() }.clone();
    r.global_v4 = unsafe { (&v.global_v4).as_option() }.map(|x| socket_addr_v4_from_ffi(x));
    r.global_v6 = unsafe { (&v.global_v6).as_option() }.map(|x| socket_addr_v6_from_ffi(x));
    r.captive_portal = unsafe { (&v.captive_portal).as_option() }.map(|x| *x);
    r
}

pub fn iroh_address_lookup_ServiceLabels_to(v: iroh::address_lookup::ServiceLabels) -> iroh_address_lookup_ServiceLabels {
    iroh_address_lookup_ServiceLabels {
        service: awiroh_String::new(String::from(v.service)),
    }
}

pub fn iroh_address_lookup_ServiceLabels_from(v: &iroh_address_lookup_ServiceLabels) -> iroh::address_lookup::ServiceLabels {
    iroh::address_lookup::ServiceLabels {
        service: unsafe { (&v.service).as_str() }.to_owned(),
    }
}

pub fn iroh_metrics_AddressLookupMetrics_to(v: &iroh::metrics::AddressLookupMetrics) -> iroh_metrics_AddressLookupMetrics {
    iroh_metrics_AddressLookupMetrics {
        lookups: (v.lookups).get(),
        lookups_failed: (v.lookups_failed).get(),
    }
}

pub fn iroh_metrics_NetReportMetrics_to(v: &iroh::metrics::NetReportMetrics) -> iroh_metrics_NetReportMetrics {
    iroh_metrics_NetReportMetrics {
        reports: (v.reports).get(),
        reports_full: (v.reports_full).get(),
        portmap_attempts: (v.portmap_attempts).get(),
        portmap_external_address_updated: (v.portmap_external_address_updated).get(),
    }
}

pub fn iroh_metrics_SocketMetrics_to(v: &iroh::metrics::SocketMetrics) -> iroh_metrics_SocketMetrics {
    iroh_metrics_SocketMetrics {
        update_direct_addrs: (v.update_direct_addrs).get(),
        send_ipv4: (v.send_ipv4).get(),
        send_ipv6: (v.send_ipv6).get(),
        send_relay: (v.send_relay).get(),
        send_relay_queue_full: (v.send_relay_queue_full).get(),
        recv_data_relay: (v.recv_data_relay).get(),
        recv_data_custom: (v.recv_data_custom).get(),
        recv_data_ipv4: (v.recv_data_ipv4).get(),
        recv_data_ipv6: (v.recv_data_ipv6).get(),
        recv_datagrams: (v.recv_datagrams).get(),
        recv_gro_datagrams: (v.recv_gro_datagrams).get(),
        relay_home_change: (v.relay_home_change).get(),
        relay_conns_success: (v.relay_conns_success).get(),
        relay_conns_failed: (v.relay_conns_failed).get(),
        relay_conns_closed: (v.relay_conns_closed).get(),
        relay_conns_ratelimited: (v.relay_conns_ratelimited).get(),
        holepunch_attempts: (v.holepunch_attempts).get(),
        paths_direct: (v.paths_direct).get(),
        paths_relay: (v.paths_relay).get(),
        paths_custom: (v.paths_custom).get(),
        num_conns_direct: (v.num_conns_direct).get(),
        num_conns_opened: (v.num_conns_opened).get(),
        num_conns_closed: (v.num_conns_closed).get(),
        transport_ip_paths_added: (v.transport_ip_paths_added).get(),
        transport_ip_paths_removed: (v.transport_ip_paths_removed).get(),
        transport_relay_paths_added: (v.transport_relay_paths_added).get(),
        transport_relay_paths_removed: (v.transport_relay_paths_removed).get(),
        transport_custom_paths_added: (v.transport_custom_paths_added).get(),
        transport_custom_paths_removed: (v.transport_custom_paths_removed).get(),
        actor_tick_main: (v.actor_tick_main).get(),
        actor_tick_msg: (v.actor_tick_msg).get(),
        actor_tick_re_stun: (v.actor_tick_re_stun).get(),
        actor_tick_portmap_changed: (v.actor_tick_portmap_changed).get(),
        actor_tick_direct_addr_heartbeat: (v.actor_tick_direct_addr_heartbeat).get(),
        actor_link_change: (v.actor_link_change).get(),
        actor_tick_other: (v.actor_tick_other).get(),
    }
}

pub fn iroh_metrics_EndpointMetrics_to(v: iroh::metrics::EndpointMetrics) -> iroh_metrics_EndpointMetrics {
    iroh_metrics_EndpointMetrics {
        socket: iroh_metrics_SocketMetrics_to(&*v.socket),
        net_report: iroh_metrics_NetReportMetrics_to(&*v.net_report),
        address_lookup: iroh_metrics_AddressLookupMetrics_to(&*v.address_lookup),
    }
}

pub fn iroh_services_net_diagnostics_PortMapProbe_to(v: iroh_services::net_diagnostics::PortMapProbe) -> iroh_services_net_diagnostics_PortMapProbe {
    iroh_services_net_diagnostics_PortMapProbe {
        upnp: v.upnp,
        pcp: v.pcp,
        nat_pmp: v.nat_pmp,
    }
}

pub fn iroh_services_net_diagnostics_PortMapProbe_from(v: &iroh_services_net_diagnostics_PortMapProbe) -> iroh_services::net_diagnostics::PortMapProbe {
    iroh_services::net_diagnostics::PortMapProbe {
        upnp: *&v.upnp,
        pcp: *&v.pcp,
        nat_pmp: *&v.nat_pmp,
    }
}

pub fn iroh_services_Pong_to(v: &iroh_services::Pong) -> iroh_services_Pong {
    iroh_services_Pong {
        req_id: v.req_id,
    }
}

pub fn iroh_services_Pong_from(v: &iroh_services_Pong) -> iroh_services::Pong {
    iroh_services::Pong {
        req_id: *&v.req_id,
    }
}

pub fn iroh_services_net_diagnostics_DiagnosticsReport_to(v: iroh_services::net_diagnostics::DiagnosticsReport) -> iroh_services_net_diagnostics_DiagnosticsReport {
    iroh_services_net_diagnostics_DiagnosticsReport {
        endpoint_id: iroh_PublicKey_to(v.endpoint_id),
        net_report: awiroh_Option::new((v.net_report).map(|x| iroh_unstable_net_report_NetReport_to(x))),
        direct_addrs: awiroh_Vec::new((v.direct_addrs).into_iter().map(|x| socket_addr_to_ffi(x)).collect()),
        portmap_probe: awiroh_Option::new((v.portmap_probe).map(|x| iroh_services_net_diagnostics_PortMapProbe_to(x))),
        iroh_version: awiroh_String::new(String::from(v.iroh_version)),
        iroh_services_version: awiroh_String::new(String::from(v.iroh_services_version)),
    }
}

pub fn iroh_services_net_diagnostics_DiagnosticsReport_from(v: &iroh_services_net_diagnostics_DiagnosticsReport) -> iroh_services::net_diagnostics::DiagnosticsReport {
    iroh_services::net_diagnostics::DiagnosticsReport {
        endpoint_id: iroh_PublicKey_from(&v.endpoint_id),
        net_report: unsafe { (&v.net_report).as_option() }.map(|x| iroh_unstable_net_report_NetReport_from(x)),
        direct_addrs: unsafe { (&v.direct_addrs).as_slice() }.iter().map(|x| socket_addr_from_ffi(x)).collect::<Vec<_>>(),
        portmap_probe: unsafe { (&v.portmap_probe).as_option() }.map(|x| iroh_services_net_diagnostics_PortMapProbe_from(x)),
        iroh_version: unsafe { (&v.iroh_version).as_str() }.to_owned(),
        iroh_services_version: unsafe { (&v.iroh_services_version).as_str() }.to_owned(),
    }
}

pub fn iroh_PublicKey_to(v: iroh::PublicKey) -> iroh_PublicKey {
    iroh_PublicKey { bytes: *v.as_bytes() }
}

pub fn iroh_PublicKey_from(v: &iroh_PublicKey) -> iroh::PublicKey {
    iroh::PublicKey::from_bytes(&v.bytes).expect("invalid PublicKey")
}

pub fn iroh_Signature_to(v: iroh::Signature) -> iroh_Signature {
    iroh_Signature { bytes: v.to_bytes() }
}

pub fn iroh_Signature_from(v: &iroh_Signature) -> iroh::Signature {
    iroh::Signature::from_bytes(&v.bytes)
}

pub fn iroh_endpoint_VarInt_to(v: iroh::endpoint::VarInt) -> iroh_endpoint_VarInt {
    iroh_endpoint_VarInt { value: v.into_inner() }
}

pub fn iroh_endpoint_VarInt_from(v: &iroh_endpoint_VarInt) -> iroh::endpoint::VarInt {
    iroh::endpoint::VarInt::from_u64(v.value).expect("VarInt out of range")
}

pub fn iroh_endpoint_PathId_to(v: iroh::endpoint::PathId) -> iroh_endpoint_PathId {
    iroh_endpoint_PathId { value: crate::rt::path_id_u32(v) }
}

pub fn iroh_endpoint_PathId_from(v: &iroh_endpoint_PathId) -> iroh::endpoint::PathId {
    iroh::endpoint::PathId::from(v.value)
}

pub fn iroh_endpoint_StreamId_to(v: iroh::endpoint::StreamId) -> iroh_endpoint_StreamId {
    iroh_endpoint_StreamId { value: u64::from(v) }
}

pub fn iroh_endpoint_StreamId_from(v: &iroh_endpoint_StreamId) -> iroh::endpoint::StreamId {
    iroh::endpoint::StreamId::from(iroh::endpoint::VarInt::from_u64(v.value).expect("StreamId out of range"))
}

pub fn iroh_endpoint_TransportErrorCode_to(v: iroh::endpoint::TransportErrorCode) -> iroh_endpoint_TransportErrorCode {
    iroh_endpoint_TransportErrorCode { value: u64::from(v) }
}

pub fn iroh_endpoint_TransportErrorCode_from(v: &iroh_endpoint_TransportErrorCode) -> iroh::endpoint::TransportErrorCode {
    iroh::endpoint::TransportErrorCode::from(iroh::endpoint::VarInt::from_u64(v.value).expect("TransportErrorCode out of range"))
}

pub fn iroh_endpoint_IdleTimeout_to(v: iroh::endpoint::IdleTimeout) -> iroh_endpoint_IdleTimeout {
    iroh_endpoint_IdleTimeout { value: iroh_endpoint_VarInt_to(unsafe { std::mem::transmute::<iroh::endpoint::IdleTimeout, iroh::endpoint::VarInt>(v) }) }
}

pub fn iroh_endpoint_IdleTimeout_from(v: &iroh_endpoint_IdleTimeout) -> iroh::endpoint::IdleTimeout {
    iroh::endpoint::IdleTimeout::from(iroh_endpoint_VarInt_from(&v.value))
}

pub fn iroh_endpoint_StreamInfo_to(v: noq_proto::StreamInfo) -> iroh_endpoint_StreamInfo {
    iroh_endpoint_StreamInfo { value: unsafe { std::mem::transmute::<noq_proto::StreamInfo, u8>(v) } }
}

pub fn iroh_endpoint_DatagramInfo_to(v: noq_proto::DatagramInfo) -> iroh_endpoint_DatagramInfo {
    iroh_endpoint_DatagramInfo { value: unsafe { std::mem::transmute::<noq_proto::DatagramInfo, u8>(v) } }
}

pub fn iroh_endpoint_DirectAddrType_to(v: iroh::endpoint::DirectAddrType) -> iroh_endpoint_DirectAddrType {
    #[allow(unreachable_patterns)]
    match v {
        iroh::endpoint::DirectAddrType::Unknown { .. } => iroh_endpoint_DirectAddrType::Unknown,
        iroh::endpoint::DirectAddrType::Local { .. } => iroh_endpoint_DirectAddrType::Local,
        iroh::endpoint::DirectAddrType::Qad { .. } => iroh_endpoint_DirectAddrType::Qad,
        iroh::endpoint::DirectAddrType::Portmapped { .. } => iroh_endpoint_DirectAddrType::Portmapped,
        iroh::endpoint::DirectAddrType::Qad4LocalPort { .. } => iroh_endpoint_DirectAddrType::Qad4LocalPort,
        iroh::endpoint::DirectAddrType::Config { .. } => iroh_endpoint_DirectAddrType::Config,
        _ => unreachable!(),
    }
}

pub fn iroh_endpoint_DirectAddrType_from(v: &iroh_endpoint_DirectAddrType) -> iroh::endpoint::DirectAddrType {
    match v {
        iroh_endpoint_DirectAddrType::Unknown => iroh::endpoint::DirectAddrType::Unknown,
        iroh_endpoint_DirectAddrType::Local => iroh::endpoint::DirectAddrType::Local,
        iroh_endpoint_DirectAddrType::Qad => iroh::endpoint::DirectAddrType::Qad,
        iroh_endpoint_DirectAddrType::Portmapped => iroh::endpoint::DirectAddrType::Portmapped,
        iroh_endpoint_DirectAddrType::Qad4LocalPort => iroh::endpoint::DirectAddrType::Qad4LocalPort,
        iroh_endpoint_DirectAddrType::Config => iroh::endpoint::DirectAddrType::Config,
    }
}

pub fn iroh_endpoint_TransportAddrUsage_to(v: iroh::endpoint::TransportAddrUsage) -> iroh_endpoint_TransportAddrUsage {
    #[allow(unreachable_patterns)]
    match v {
        iroh::endpoint::TransportAddrUsage::Active { .. } => iroh_endpoint_TransportAddrUsage::Active,
        iroh::endpoint::TransportAddrUsage::Inactive { .. } => iroh_endpoint_TransportAddrUsage::Inactive,
        _ => unreachable!(),
    }
}

pub fn iroh_endpoint_TransportAddrUsage_from(v: &iroh_endpoint_TransportAddrUsage) -> iroh::endpoint::TransportAddrUsage {
    match v {
        iroh_endpoint_TransportAddrUsage::Active => iroh::endpoint::TransportAddrUsage::Active,
        iroh_endpoint_TransportAddrUsage::Inactive => iroh::endpoint::TransportAddrUsage::Inactive,
    }
}

pub fn iroh_endpoint_PortmapperConfig_to(v: iroh::endpoint::PortmapperConfig) -> iroh_endpoint_PortmapperConfig {
    #[allow(unreachable_patterns)]
    match v {
        iroh::endpoint::PortmapperConfig::Enabled { .. } => iroh_endpoint_PortmapperConfig::Enabled,
        iroh::endpoint::PortmapperConfig::Disabled { .. } => iroh_endpoint_PortmapperConfig::Disabled,
        _ => unreachable!(),
    }
}

pub fn iroh_endpoint_BeforeConnectOutcome_to(v: iroh::endpoint::BeforeConnectOutcome) -> iroh_endpoint_BeforeConnectOutcome {
    #[allow(unreachable_patterns)]
    match v {
        iroh::endpoint::BeforeConnectOutcome::Accept { .. } => iroh_endpoint_BeforeConnectOutcome::Accept,
        iroh::endpoint::BeforeConnectOutcome::Reject { .. } => iroh_endpoint_BeforeConnectOutcome::Reject,
        _ => unreachable!(),
    }
}

pub fn iroh_endpoint_BeforeConnectOutcome_from(v: &iroh_endpoint_BeforeConnectOutcome) -> iroh::endpoint::BeforeConnectOutcome {
    match v {
        iroh_endpoint_BeforeConnectOutcome::Accept => iroh::endpoint::BeforeConnectOutcome::Accept,
        iroh_endpoint_BeforeConnectOutcome::Reject => iroh::endpoint::BeforeConnectOutcome::Reject,
    }
}

pub fn iroh_protocol_IncomingFilterOutcome_to(v: iroh::protocol::IncomingFilterOutcome) -> iroh_protocol_IncomingFilterOutcome {
    #[allow(unreachable_patterns)]
    match v {
        iroh::protocol::IncomingFilterOutcome::Accept { .. } => iroh_protocol_IncomingFilterOutcome::Accept,
        iroh::protocol::IncomingFilterOutcome::Retry { .. } => iroh_protocol_IncomingFilterOutcome::Retry,
        iroh::protocol::IncomingFilterOutcome::Reject { .. } => iroh_protocol_IncomingFilterOutcome::Reject,
        iroh::protocol::IncomingFilterOutcome::Ignore { .. } => iroh_protocol_IncomingFilterOutcome::Ignore,
        _ => unreachable!(),
    }
}

pub fn iroh_protocol_IncomingFilterOutcome_from(v: &iroh_protocol_IncomingFilterOutcome) -> iroh::protocol::IncomingFilterOutcome {
    match v {
        iroh_protocol_IncomingFilterOutcome::Accept => iroh::protocol::IncomingFilterOutcome::Accept,
        iroh_protocol_IncomingFilterOutcome::Retry => iroh::protocol::IncomingFilterOutcome::Retry,
        iroh_protocol_IncomingFilterOutcome::Reject => iroh::protocol::IncomingFilterOutcome::Reject,
        iroh_protocol_IncomingFilterOutcome::Ignore => iroh::protocol::IncomingFilterOutcome::Ignore,
    }
}

pub fn iroh_unstable_net_report_Probe_to(v: iroh::unstable_net_report::Probe) -> iroh_unstable_net_report_Probe {
    #[allow(unreachable_patterns)]
    match v {
        iroh::unstable_net_report::Probe::Https { .. } => iroh_unstable_net_report_Probe::Https,
        iroh::unstable_net_report::Probe::QadIpv4 { .. } => iroh_unstable_net_report_Probe::QadIpv4,
        iroh::unstable_net_report::Probe::QadIpv6 { .. } => iroh_unstable_net_report_Probe::QadIpv6,
        _ => unreachable!(),
    }
}

pub fn iroh_unstable_net_report_Probe_from(v: &iroh_unstable_net_report_Probe) -> iroh::unstable_net_report::Probe {
    match v {
        iroh_unstable_net_report_Probe::Https => iroh::unstable_net_report::Probe::Https,
        iroh_unstable_net_report_Probe::QadIpv4 => iroh::unstable_net_report::Probe::QadIpv4,
        iroh_unstable_net_report_Probe::QadIpv6 => iroh::unstable_net_report::Probe::QadIpv6,
    }
}

pub fn iroh_dns_FallbackMode_to(v: iroh::dns::FallbackMode) -> iroh_dns_FallbackMode {
    #[allow(unreachable_patterns)]
    match v {
        iroh::dns::FallbackMode::Never { .. } => iroh_dns_FallbackMode::Never,
        iroh::dns::FallbackMode::Eager { .. } => iroh_dns_FallbackMode::Eager,
        iroh::dns::FallbackMode::IfSystemEmpty { .. } => iroh_dns_FallbackMode::IfSystemEmpty,
        iroh::dns::FallbackMode::Deferred { .. } => iroh_dns_FallbackMode::Deferred,
        _ => unreachable!(),
    }
}

pub fn iroh_dns_FallbackMode_from(v: &iroh_dns_FallbackMode) -> iroh::dns::FallbackMode {
    match v {
        iroh_dns_FallbackMode::Never => iroh::dns::FallbackMode::Never,
        iroh_dns_FallbackMode::Eager => iroh::dns::FallbackMode::Eager,
        iroh_dns_FallbackMode::IfSystemEmpty => iroh::dns::FallbackMode::IfSystemEmpty,
        iroh_dns_FallbackMode::Deferred => iroh::dns::FallbackMode::Deferred,
    }
}

pub fn iroh_dns_DnsProtocol_to(v: iroh::dns::DnsProtocol) -> iroh_dns_DnsProtocol {
    #[allow(unreachable_patterns)]
    match v {
        iroh::dns::DnsProtocol::Udp { .. } => iroh_dns_DnsProtocol::Udp,
        iroh::dns::DnsProtocol::Tcp { .. } => iroh_dns_DnsProtocol::Tcp,
        iroh::dns::DnsProtocol::Tls { .. } => iroh_dns_DnsProtocol::Tls,
        iroh::dns::DnsProtocol::Https { .. } => iroh_dns_DnsProtocol::Https,
        _ => unreachable!(),
    }
}

pub fn iroh_dns_DnsProtocol_from(v: &iroh_dns_DnsProtocol) -> iroh::dns::DnsProtocol {
    match v {
        iroh_dns_DnsProtocol::Udp => iroh::dns::DnsProtocol::Udp,
        iroh_dns_DnsProtocol::Tcp => iroh::dns::DnsProtocol::Tcp,
        iroh_dns_DnsProtocol::Tls => iroh::dns::DnsProtocol::Tls,
        iroh_dns_DnsProtocol::Https => iroh::dns::DnsProtocol::Https,
    }
}

pub fn iroh_RelayProtocolVersion_to(v: iroh::RelayProtocolVersion) -> iroh_RelayProtocolVersion {
    #[allow(unreachable_patterns)]
    match v {
        iroh::RelayProtocolVersion::V1 { .. } => iroh_RelayProtocolVersion::V1,
        iroh::RelayProtocolVersion::V2 { .. } => iroh_RelayProtocolVersion::V2,
        iroh::RelayProtocolVersion::V3 { .. } => iroh_RelayProtocolVersion::V3,
        _ => unreachable!(),
    }
}

pub fn iroh_RelayProtocolVersion_from(v: &iroh_RelayProtocolVersion) -> iroh::RelayProtocolVersion {
    match v {
        iroh_RelayProtocolVersion::V1 => iroh::RelayProtocolVersion::V1,
        iroh_RelayProtocolVersion::V2 => iroh::RelayProtocolVersion::V2,
        iroh_RelayProtocolVersion::V3 => iroh::RelayProtocolVersion::V3,
    }
}

pub fn iroh_endpoint_Dir_to(v: iroh::endpoint::Dir) -> iroh_endpoint_Dir {
    #[allow(unreachable_patterns)]
    match v {
        iroh::endpoint::Dir::Bi { .. } => iroh_endpoint_Dir::Bi,
        iroh::endpoint::Dir::Uni { .. } => iroh_endpoint_Dir::Uni,
        _ => unreachable!(),
    }
}

pub fn iroh_endpoint_Dir_from(v: &iroh_endpoint_Dir) -> iroh::endpoint::Dir {
    match v {
        iroh_endpoint_Dir::Bi => iroh::endpoint::Dir::Bi,
        iroh_endpoint_Dir::Uni => iroh::endpoint::Dir::Uni,
    }
}

pub fn iroh_endpoint_Side_to(v: iroh::endpoint::Side) -> iroh_endpoint_Side {
    #[allow(unreachable_patterns)]
    match v {
        iroh::endpoint::Side::Client { .. } => iroh_endpoint_Side::Client,
        iroh::endpoint::Side::Server { .. } => iroh_endpoint_Side::Server,
        _ => unreachable!(),
    }
}

pub fn iroh_endpoint_Side_from(v: &iroh_endpoint_Side) -> iroh::endpoint::Side {
    match v {
        iroh_endpoint_Side::Client => iroh::endpoint::Side::Client,
        iroh_endpoint_Side::Server => iroh::endpoint::Side::Server,
    }
}

pub fn iroh_TransportAddr_to(v: iroh::TransportAddr) -> iroh_TransportAddr {
    #[allow(unreachable_patterns)]
    match v {
        iroh::TransportAddr::Relay { 0: _0, .. } => iroh_TransportAddr::Relay(awiroh_Box::new(_0)),
        iroh::TransportAddr::Ip { 0: _0, .. } => iroh_TransportAddr::Ip(socket_addr_to_ffi(_0)),
        iroh::TransportAddr::Custom { 0: _0, .. } => iroh_TransportAddr::Custom(awiroh_Box::new(_0)),
        _ => unreachable!(),
    }
}

pub fn iroh_TransportAddr_from(v: &iroh_TransportAddr) -> iroh::TransportAddr {
    match v {
        iroh_TransportAddr::Relay(_0) => iroh::TransportAddr::Relay(unsafe { (_0).as_ref() }.clone()),
        iroh_TransportAddr::Ip(_0) => iroh::TransportAddr::Ip(socket_addr_from_ffi(_0)),
        iroh_TransportAddr::Custom(_0) => iroh::TransportAddr::Custom(unsafe { (_0).as_ref() }.clone()),
    }
}

pub fn iroh_endpoint_RelayMode_to(v: iroh::endpoint::RelayMode) -> iroh_endpoint_RelayMode {
    #[allow(unreachable_patterns)]
    match v {
        iroh::endpoint::RelayMode::Disabled { .. } => iroh_endpoint_RelayMode::Disabled,
        iroh::endpoint::RelayMode::Default { .. } => iroh_endpoint_RelayMode::Default,
        iroh::endpoint::RelayMode::Staging { .. } => iroh_endpoint_RelayMode::Staging,
        iroh::endpoint::RelayMode::Custom { 0: _0, .. } => iroh_endpoint_RelayMode::Custom(awiroh_Box::new(_0)),
        _ => unreachable!(),
    }
}

pub fn iroh_endpoint_RelayMode_from(v: &iroh_endpoint_RelayMode) -> iroh::endpoint::RelayMode {
    match v {
        iroh_endpoint_RelayMode::Disabled => iroh::endpoint::RelayMode::Disabled,
        iroh_endpoint_RelayMode::Default => iroh::endpoint::RelayMode::Default,
        iroh_endpoint_RelayMode::Staging => iroh::endpoint::RelayMode::Staging,
        iroh_endpoint_RelayMode::Custom(_0) => iroh::endpoint::RelayMode::Custom(unsafe { (_0).as_ref() }.clone()),
    }
}

pub fn iroh_endpoint_PathEvent_to(v: iroh::endpoint::PathEvent) -> iroh_endpoint_PathEvent {
    #[allow(unreachable_patterns)]
    match v {
        iroh::endpoint::PathEvent::Opened { id, remote_addr, local_addr, .. } => iroh_endpoint_PathEvent::Opened { id: iroh_endpoint_PathId_to(id), remote_addr: iroh_TransportAddr_to(remote_addr), local_addr: iroh_endpoint_LocalTransportAddr_to(local_addr) },
        iroh::endpoint::PathEvent::Closed { id, remote_addr, local_addr, last_stats, .. } => iroh_endpoint_PathEvent::Closed { id: iroh_endpoint_PathId_to(id), remote_addr: iroh_TransportAddr_to(remote_addr), local_addr: iroh_endpoint_LocalTransportAddr_to(local_addr), last_stats: awiroh_Box::new(iroh_endpoint_PathStats_to(*last_stats)) },
        iroh::endpoint::PathEvent::Selected { id, remote_addr, local_addr, .. } => iroh_endpoint_PathEvent::Selected { id: iroh_endpoint_PathId_to(id), remote_addr: iroh_TransportAddr_to(remote_addr), local_addr: iroh_endpoint_LocalTransportAddr_to(local_addr) },
        iroh::endpoint::PathEvent::Lagged { missed, .. } => iroh_endpoint_PathEvent::Lagged { missed: missed },
        _ => unreachable!(),
    }
}

pub fn iroh_endpoint_LocalTransportAddr_to(v: iroh::endpoint::LocalTransportAddr) -> iroh_endpoint_LocalTransportAddr {
    #[allow(unreachable_patterns)]
    match v {
        iroh::endpoint::LocalTransportAddr::Ip { 0: _0, .. } => iroh_endpoint_LocalTransportAddr::Ip(awiroh_Option::new((_0).map(|x| ip_addr_to_ffi(x)))),
        iroh::endpoint::LocalTransportAddr::Relay { 0: _0, .. } => iroh_endpoint_LocalTransportAddr::Relay(awiroh_Box::new(_0)),
        iroh::endpoint::LocalTransportAddr::Custom { 0: _0, .. } => iroh_endpoint_LocalTransportAddr::Custom(match _0 { Some(x) => awiroh_Box::new(x), None => awiroh_Box::null() }),
        _ => unreachable!(),
    }
}

pub fn iroh_endpoint_LocalTransportAddr_from(v: &iroh_endpoint_LocalTransportAddr) -> iroh::endpoint::LocalTransportAddr {
    match v {
        iroh_endpoint_LocalTransportAddr::Ip(_0) => iroh::endpoint::LocalTransportAddr::Ip(unsafe { (_0).as_option() }.map(|x| ip_addr_from_ffi(x))),
        iroh_endpoint_LocalTransportAddr::Relay(_0) => iroh::endpoint::LocalTransportAddr::Relay(unsafe { (_0).as_ref() }.clone()),
        iroh_endpoint_LocalTransportAddr::Custom(_0) => iroh::endpoint::LocalTransportAddr::Custom(if (_0).is_null() { None } else { Some(unsafe { (_0).as_ref() }.clone()) }),
    }
}

pub fn iroh_endpoint_IncomingAddr_to(v: iroh::endpoint::IncomingAddr) -> iroh_endpoint_IncomingAddr {
    #[allow(unreachable_patterns)]
    match v {
        iroh::endpoint::IncomingAddr::Ip { 0: _0, .. } => iroh_endpoint_IncomingAddr::Ip(socket_addr_to_ffi(_0)),
        iroh::endpoint::IncomingAddr::Relay { url, endpoint_id, .. } => iroh_endpoint_IncomingAddr::Relay { url: awiroh_Box::new(url), endpoint_id: iroh_PublicKey_to(endpoint_id) },
        iroh::endpoint::IncomingAddr::Custom { 0: _0, .. } => iroh_endpoint_IncomingAddr::Custom(awiroh_Box::new(_0)),
        _ => unreachable!(),
    }
}

pub fn iroh_endpoint_IncomingAddr_from(v: &iroh_endpoint_IncomingAddr) -> iroh::endpoint::IncomingAddr {
    match v {
        iroh_endpoint_IncomingAddr::Ip(_0) => iroh::endpoint::IncomingAddr::Ip(socket_addr_from_ffi(_0)),
        iroh_endpoint_IncomingAddr::Relay { url, endpoint_id } => iroh::endpoint::IncomingAddr::Relay { url: unsafe { (url).as_ref() }.clone(), endpoint_id: iroh_PublicKey_from(endpoint_id) },
        iroh_endpoint_IncomingAddr::Custom(_0) => iroh::endpoint::IncomingAddr::Custom(unsafe { (_0).as_ref() }.clone()),
    }
}

pub fn iroh_endpoint_AfterHandshakeOutcome_to(v: iroh::endpoint::AfterHandshakeOutcome) -> iroh_endpoint_AfterHandshakeOutcome {
    #[allow(unreachable_patterns)]
    match v {
        iroh::endpoint::AfterHandshakeOutcome::Accept { .. } => iroh_endpoint_AfterHandshakeOutcome::Accept,
        iroh::endpoint::AfterHandshakeOutcome::Reject { error_code, reason, .. } => iroh_endpoint_AfterHandshakeOutcome::Reject { error_code: iroh_endpoint_VarInt_to(error_code), reason: awiroh_Vec::new((reason).into_iter().map(|x| x).collect()) },
        _ => unreachable!(),
    }
}

pub fn iroh_endpoint_AfterHandshakeOutcome_from(v: &iroh_endpoint_AfterHandshakeOutcome) -> iroh::endpoint::AfterHandshakeOutcome {
    match v {
        iroh_endpoint_AfterHandshakeOutcome::Accept => iroh::endpoint::AfterHandshakeOutcome::Accept,
        iroh_endpoint_AfterHandshakeOutcome::Reject { error_code, reason } => iroh::endpoint::AfterHandshakeOutcome::Reject { error_code: iroh_endpoint_VarInt_from(error_code), reason: unsafe { (reason).as_slice() }.iter().map(|x| *x).collect::<Vec<_>>() },
    }
}

pub fn iroh_endpoint_ZeroRttStatus_to(v: iroh::endpoint::ZeroRttStatus) -> iroh_endpoint_ZeroRttStatus {
    #[allow(unreachable_patterns)]
    match v {
        iroh::endpoint::ZeroRttStatus::Accepted { 0: _0, .. } => iroh_endpoint_ZeroRttStatus::Accepted(awiroh_Box::new(_0)),
        iroh::endpoint::ZeroRttStatus::Rejected { 0: _0, .. } => iroh_endpoint_ZeroRttStatus::Rejected(awiroh_Box::new(_0)),
        _ => unreachable!(),
    }
}

pub fn iroh_endpoint_ZeroRttStatus_from(v: &iroh_endpoint_ZeroRttStatus) -> iroh::endpoint::ZeroRttStatus {
    match v {
        iroh_endpoint_ZeroRttStatus::Accepted(_0) => iroh::endpoint::ZeroRttStatus::Accepted(unsafe { (_0).as_ref() }.clone()),
        iroh_endpoint_ZeroRttStatus::Rejected(_0) => iroh::endpoint::ZeroRttStatus::Rejected(unsafe { (_0).as_ref() }.clone()),
    }
}

pub fn iroh_endpoint_ConnectionError_to(v: iroh::endpoint::ConnectionError) -> iroh_endpoint_ConnectionError {
    #[allow(unreachable_patterns)]
    match v {
        iroh::endpoint::ConnectionError::VersionMismatch { .. } => iroh_endpoint_ConnectionError::VersionMismatch,
        iroh::endpoint::ConnectionError::TransportError { 0: _0, .. } => iroh_endpoint_ConnectionError::TransportError(iroh_endpoint_TransportError_to(_0)),
        iroh::endpoint::ConnectionError::ConnectionClosed { 0: _0, .. } => iroh_endpoint_ConnectionError::ConnectionClosed(iroh_endpoint_ConnectionClose_to(_0)),
        iroh::endpoint::ConnectionError::ApplicationClosed { 0: _0, .. } => iroh_endpoint_ConnectionError::ApplicationClosed(iroh_endpoint_ApplicationClose_to(_0)),
        iroh::endpoint::ConnectionError::Reset { .. } => iroh_endpoint_ConnectionError::Reset,
        iroh::endpoint::ConnectionError::TimedOut { .. } => iroh_endpoint_ConnectionError::TimedOut,
        iroh::endpoint::ConnectionError::LocallyClosed { .. } => iroh_endpoint_ConnectionError::LocallyClosed,
        iroh::endpoint::ConnectionError::CidsExhausted { .. } => iroh_endpoint_ConnectionError::CidsExhausted,
        _ => unreachable!(),
    }
}

