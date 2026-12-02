using IrohSys = global::AWIrohServices.IrohServicesSys;

using System.Runtime.InteropServices;

namespace AWIrohServices;

#pragma warning disable CA1401
#pragma warning disable CA1707
#pragma warning disable CS1591
#pragma warning disable IDE1006

public abstract unsafe partial class IrohServicesSys
{
    [DllImport(Lib)] public static extern iroh_endpoint_Builder* iroh_endpoint_Builder_new_IrohServicesPreset(iroh_services_IrohServicesPreset* a_preset);
    [DllImport(Lib)] public static extern iroh_endpoint_Builder* iroh_endpoint_Builder_preset_IrohServicesPreset(iroh_endpoint_Builder* self, iroh_services_IrohServicesPreset* a_preset);
    [DllImport(Lib)] public static extern iroh_endpoint_Builder* iroh_endpoint_Endpoint_builder_IrohServicesPreset(iroh_services_IrohServicesPreset* a_preset);
    [DllImport(Lib)] public static extern awiroh_Task* iroh_endpoint_Endpoint_bind_IrohServicesPreset(iroh_services_IrohServicesPreset* a_preset, delegate* unmanaged<void*, uint, void*, awiroh_String*, void> cb, void* user);
    [DllImport(Lib)] public static extern iroh_protocol_RouterBuilder* iroh_protocol_RouterBuilder_accept_ClientHost(iroh_protocol_RouterBuilder* self, byte* a_alpn_ptr, nuint a_alpn_len, iroh_services_ClientHost* a_handler);
    [DllImport(Lib)] public static extern iroh_services_api_secret_ApiSecret* iroh_services_api_secret_ApiSecret_new(iroh_SecretKey* a_secret, iroh_EndpointAddr* a_remote);
    [DllImport(Lib)] public static extern awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_iroh_services_api_secret_FromEnvError iroh_services_api_secret_ApiSecret_from_env_var(awiroh_String* a_env_var);
    [DllImport(Lib)] public static extern iroh_EndpointAddr iroh_services_api_secret_ApiSecret_addr(iroh_services_api_secret_ApiSecret* self);
    [DllImport(Lib)] public static extern iroh_services_api_secret_ApiSecret* iroh_services_api_secret_ApiSecret_clone(iroh_services_api_secret_ApiSecret* self);
    [DllImport(Lib)] public static extern awiroh_String iroh_services_api_secret_ApiSecret_to_string(iroh_services_api_secret_ApiSecret* self);
    [DllImport(Lib)] public static extern awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_awiroh_String iroh_services_api_secret_ApiSecret_from_str(awiroh_String* a_s);
    [DllImport(Lib)] public static extern iroh_services_caps_Caps* iroh_services_caps_Caps_client();
    [DllImport(Lib)] public static extern iroh_services_caps_Caps* iroh_services_caps_Caps_relay_use();
    [DllImport(Lib)] public static extern iroh_services_caps_Caps* iroh_services_caps_Caps_net_diagnostics_get_any();
    [DllImport(Lib)] public static extern bool iroh_services_caps_Caps_eq(iroh_services_caps_Caps* self, iroh_services_caps_Caps* a_other);
    [DllImport(Lib)] public static extern iroh_services_caps_Caps* iroh_services_caps_Caps_clone(iroh_services_caps_Caps* self);
    [DllImport(Lib)] public static extern iroh_services_caps_OpenSshKeyError* iroh_services_caps_OpenSshKeyError_new(awiroh_String* a_reason);
    [DllImport(Lib)] public static extern iroh_services_caps_OpenSshKeyError* iroh_services_caps_OpenSshKeyError_from_0(iroh_services_caps_OpenSshKeyError* a_value);
    [DllImport(Lib)] public static extern iroh_services_caps_OpenSshKeyError* iroh_services_caps_OpenSshKeyError_from_1(iroh_services_caps_OpenSshKeyError* a_value);
    [DllImport(Lib)] public static extern awiroh_String iroh_services_caps_OpenSshKeyError_to_string(iroh_services_caps_OpenSshKeyError* self);
    [DllImport(Lib)] public static extern iroh_services_ClientHost* iroh_services_ClientHost_new(iroh_endpoint_Endpoint* a_endpoint);
    [DllImport(Lib)] public static extern awiroh_Vec_byte iroh_services_ApiToken_encode(iroh_services_ApiToken* self);
    [DllImport(Lib)] public static extern iroh_services_ApiToken* iroh_services_ApiToken_clone(iroh_services_ApiToken* self);
    [DllImport(Lib)] public static extern bool iroh_services_ApiToken_eq(iroh_services_ApiToken* self, iroh_services_ApiToken* a_other);
    [DllImport(Lib)] public static extern iroh_services_ClientBuilder* iroh_services_Client_builder(iroh_endpoint_Endpoint* a_endpoint);
    [DllImport(Lib)] public static extern awiroh_Task* iroh_services_Client_name(iroh_services_Client* self, delegate* unmanaged<void*, uint, void*, awiroh_String*, void> cb, void* user);
    [DllImport(Lib)] public static extern awiroh_Task* iroh_services_Client_group(iroh_services_Client* self, delegate* unmanaged<void*, uint, void*, awiroh_String*, void> cb, void* user);
    [DllImport(Lib)] public static extern awiroh_Task* iroh_services_Client_set_name(iroh_services_Client* self, awiroh_String* a_name, delegate* unmanaged<void*, uint, void*, awiroh_String*, void> cb, void* user);
    [DllImport(Lib)] public static extern awiroh_Task* iroh_services_Client_set_group(iroh_services_Client* self, awiroh_String* a_group, delegate* unmanaged<void*, uint, void*, awiroh_String*, void> cb, void* user);
    [DllImport(Lib)] public static extern awiroh_Task* iroh_services_Client_set_attributes(iroh_services_Client* self, awiroh_Vec_awiroh_Tuple2_awiroh_String_awiroh_String* a_attrs, delegate* unmanaged<void*, uint, void*, awiroh_String*, void> cb, void* user);
    [DllImport(Lib)] public static extern awiroh_Task* iroh_services_Client_set_attribute(iroh_services_Client* self, awiroh_String* a_key, awiroh_String* a_value, delegate* unmanaged<void*, uint, void*, awiroh_String*, void> cb, void* user);
    [DllImport(Lib)] public static extern awiroh_Task* iroh_services_Client_ping(iroh_services_Client* self, delegate* unmanaged<void*, uint, void*, awiroh_String*, void> cb, void* user);
    [DllImport(Lib)] public static extern awiroh_Task* iroh_services_Client_push_metrics(iroh_services_Client* self, delegate* unmanaged<void*, uint, void*, awiroh_String*, void> cb, void* user);
    [DllImport(Lib)] public static extern awiroh_Task* iroh_services_Client_shutdown(iroh_services_Client* self, delegate* unmanaged<void*, uint, void*, awiroh_String*, void> cb, void* user);
    [DllImport(Lib)] public static extern awiroh_Task* iroh_services_Client_grant_capability(iroh_services_Client* self, iroh_PublicKey a_remote_id, iroh_services_caps_Caps* a_caps, delegate* unmanaged<void*, uint, void*, awiroh_String*, void> cb, void* user);
    [DllImport(Lib)] public static extern awiroh_Task* iroh_services_Client_net_diagnostics(iroh_services_Client* self, bool a_send, delegate* unmanaged<void*, uint, void*, awiroh_String*, void> cb, void* user);
    [DllImport(Lib)] public static extern iroh_services_Client* iroh_services_Client_clone(iroh_services_Client* self);
    [DllImport(Lib)] public static extern iroh_services_ClientBuilder* iroh_services_ClientBuilder_new(iroh_endpoint_Endpoint* a_endpoint);
    [DllImport(Lib)] public static extern iroh_services_ClientBuilder* iroh_services_ClientBuilder_metrics_interval(iroh_services_ClientBuilder* self, std_time_Duration a_interval);
    [DllImport(Lib)] public static extern iroh_services_ClientBuilder* iroh_services_ClientBuilder_disable_metrics_interval(iroh_services_ClientBuilder* self);
    [DllImport(Lib)] public static extern awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError iroh_services_ClientBuilder_name(iroh_services_ClientBuilder* self, awiroh_String* a_name);
    [DllImport(Lib)] public static extern awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError iroh_services_ClientBuilder_group(iroh_services_ClientBuilder* self, awiroh_String* a_group);
    [DllImport(Lib)] public static extern awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError iroh_services_ClientBuilder_attributes(iroh_services_ClientBuilder* self, awiroh_Vec_awiroh_Tuple2_awiroh_String_awiroh_String* a_attrs);
    [DllImport(Lib)] public static extern awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError iroh_services_ClientBuilder_api_secret_from_env(iroh_services_ClientBuilder* self);
    [DllImport(Lib)] public static extern awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError iroh_services_ClientBuilder_api_secret_from_str(iroh_services_ClientBuilder* self, awiroh_String* a_secret_key);
    [DllImport(Lib)] public static extern iroh_services_ClientBuilder* iroh_services_ClientBuilder_api_secret(iroh_services_ClientBuilder* self, iroh_services_api_secret_ApiSecret* a_ticket);
    [DllImport(Lib)] public static extern awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError iroh_services_ClientBuilder_ssh_key(iroh_services_ClientBuilder* self, awiroh_String* a_pem);
    [DllImport(Lib)] public static extern iroh_services_ClientBuilder* iroh_services_ClientBuilder_remote(iroh_services_ClientBuilder* self, iroh_EndpointAddr* a_remote);
    [DllImport(Lib)] public static extern awiroh_Task* iroh_services_ClientBuilder_build(iroh_services_ClientBuilder* self, delegate* unmanaged<void*, uint, void*, awiroh_String*, void> cb, void* user);
    [DllImport(Lib)] public static extern iroh_services_PresetBuilder* iroh_services_IrohServicesPreset_builder();
    [DllImport(Lib)] public static extern iroh_services_api_secret_ApiSecret* iroh_services_IrohServicesPreset_api_secret(iroh_services_IrohServicesPreset* self);
    [DllImport(Lib)] public static extern iroh_services_ClientBuilder* iroh_services_IrohServicesPreset_client_builder(iroh_services_IrohServicesPreset* self, iroh_endpoint_Endpoint* a_endpoint);
    [DllImport(Lib)] public static extern iroh_services_IrohServicesPreset* iroh_services_IrohServicesPreset_clone(iroh_services_IrohServicesPreset* self);
    [DllImport(Lib)] public static extern iroh_endpoint_Builder* iroh_services_IrohServicesPreset_Preset_apply(iroh_services_IrohServicesPreset* self, iroh_endpoint_Builder* a_builder);
    [DllImport(Lib)] public static extern iroh_services_PresetBuilder* iroh_services_PresetBuilder_secret_key(iroh_services_PresetBuilder* self, iroh_SecretKey* a_secret_key);
    [DllImport(Lib)] public static extern awiroh_Result_iroh_services_PresetBuilder_ptr_iroh_services_PresetError iroh_services_PresetBuilder_relays(iroh_services_PresetBuilder* self, awiroh_Vec_awiroh_String* a_relays);
    [DllImport(Lib)] public static extern iroh_services_PresetBuilder* iroh_services_PresetBuilder_relay_mode(iroh_services_PresetBuilder* self, iroh_endpoint_RelayMode* a_mode);
    [DllImport(Lib)] public static extern iroh_services_PresetBuilder* iroh_services_PresetBuilder_relay_map(iroh_services_PresetBuilder* self, iroh_RelayMap* a_map);
    [DllImport(Lib)] public static extern awiroh_Result_iroh_services_PresetBuilder_ptr_iroh_services_PresetError iroh_services_PresetBuilder_api_secret_from_env(iroh_services_PresetBuilder* self);
    [DllImport(Lib)] public static extern awiroh_Result_iroh_services_PresetBuilder_ptr_iroh_services_PresetError iroh_services_PresetBuilder_api_secret_from_str(iroh_services_PresetBuilder* self, awiroh_String* a_secret_key);
    [DllImport(Lib)] public static extern iroh_services_PresetBuilder* iroh_services_PresetBuilder_api_secret(iroh_services_PresetBuilder* self, iroh_services_api_secret_ApiSecret* a_api_secret);
    [DllImport(Lib)] public static extern awiroh_Result_iroh_services_IrohServicesPreset_ptr_iroh_services_PresetError iroh_services_PresetBuilder_build(iroh_services_PresetBuilder* self);
    [DllImport(Lib)] public static extern iroh_services_PresetBuilder* iroh_services_PresetBuilder_clone(iroh_services_PresetBuilder* self);
    [DllImport(Lib)] public static extern iroh_services_BuildError iroh_services_BuildError_from_1(iroh_services_RemoteError* a_value);
    [DllImport(Lib)] public static extern iroh_services_BuildError iroh_services_BuildError_from_6(iroh_services_caps_OpenSshKeyError* a_value);
    [DllImport(Lib)] public static extern iroh_services_Error iroh_services_Error_from_3(iroh_services_RemoteError* a_value);
    [DllImport(Lib)] public static extern iroh_services_RemoteError iroh_services_RemoteError_from_0(iroh_services_RemoteError* a_value);
    [DllImport(Lib)] public static extern iroh_services_RemoteError iroh_services_RemoteError_from_1(iroh_services_RemoteError* a_value);
    [DllImport(Lib)] public static extern iroh_services_RemoteError iroh_services_RemoteError_from_2(iroh_services_RemoteError* a_value);
    [DllImport(Lib)] public static extern awiroh_Result_iroh_services_ApiToken_ptr_iroh_services_caps_OpenSshKeyError_ptr iroh_services_caps_create_api_token_from_openssh_pem(awiroh_String* a_pem, iroh_PublicKey a_local_id, std_time_Duration a_max_age, iroh_services_caps_Caps* a_capability);
    [DllImport(Lib)] public static extern iroh_services_ApiToken* iroh_services_caps_create_grant_token(iroh_SecretKey* a_local_secret, iroh_PublicKey a_remote_id, std_time_Duration a_max_age, iroh_services_caps_Caps* a_capability);
    [DllImport(Lib)] public static extern iroh_services_ApiToken* iroh_services_caps_create_api_token_from_secret_key(iroh_SecretKey* a_private_key, iroh_PublicKey a_local_id, std_time_Duration a_max_age, iroh_services_caps_Caps* a_capability);
    [DllImport(Lib)] public static extern awiroh_Task* iroh_services_net_diagnostics_checks_run_diagnostics(iroh_endpoint_Endpoint* a_endpoint, delegate* unmanaged<void*, uint, void*, awiroh_String*, void> cb, void* user);
    [DllImport(Lib)] public static extern iroh_services_PresetBuilder* iroh_services_preset();
    [DllImport(Lib)] public static extern void iroh_services_api_secret_ApiSecret_free(iroh_services_api_secret_ApiSecret* p);
    [DllImport(Lib)] public static extern void iroh_services_caps_Caps_free(iroh_services_caps_Caps* p);
    [DllImport(Lib)] public static extern void iroh_services_caps_OpenSshKeyError_free(iroh_services_caps_OpenSshKeyError* p);
    [DllImport(Lib)] public static extern void iroh_services_ClientHost_free(iroh_services_ClientHost* p);
    [DllImport(Lib)] public static extern void iroh_services_ApiToken_free(iroh_services_ApiToken* p);
    [DllImport(Lib)] public static extern void iroh_services_Client_free(iroh_services_Client* p);
    [DllImport(Lib)] public static extern void iroh_services_ClientBuilder_free(iroh_services_ClientBuilder* p);
    [DllImport(Lib)] public static extern void iroh_services_IrohServicesPreset_free(iroh_services_IrohServicesPreset* p);
    [DllImport(Lib)] public static extern void iroh_services_PresetBuilder_free(iroh_services_PresetBuilder* p);
    [DllImport(Lib)] public static extern void awiroh_drop_awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_iroh_services_api_secret_FromEnvError(awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_iroh_services_api_secret_FromEnvError* p);
    [DllImport(Lib)] public static extern void awiroh_drop_awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_awiroh_String(awiroh_Result_iroh_services_api_secret_ApiSecret_ptr_awiroh_String* p);
    [DllImport(Lib)] public static extern void awiroh_drop_awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError(awiroh_Result_iroh_services_ClientBuilder_ptr_iroh_services_BuildError* p);
    [DllImport(Lib)] public static extern void awiroh_drop_awiroh_Result_iroh_services_PresetBuilder_ptr_iroh_services_PresetError(awiroh_Result_iroh_services_PresetBuilder_ptr_iroh_services_PresetError* p);
    [DllImport(Lib)] public static extern void awiroh_drop_awiroh_Result_iroh_services_IrohServicesPreset_ptr_iroh_services_PresetError(awiroh_Result_iroh_services_IrohServicesPreset_ptr_iroh_services_PresetError* p);
    [DllImport(Lib)] public static extern void awiroh_drop_iroh_services_BuildError(iroh_services_BuildError* p);
    [DllImport(Lib)] public static extern void awiroh_drop_iroh_services_Error(iroh_services_Error* p);
    [DllImport(Lib)] public static extern void awiroh_drop_iroh_services_RemoteError(iroh_services_RemoteError* p);
    [DllImport(Lib)] public static extern void awiroh_drop_awiroh_Result_iroh_services_ApiToken_ptr_iroh_services_caps_OpenSshKeyError_ptr(awiroh_Result_iroh_services_ApiToken_ptr_iroh_services_caps_OpenSshKeyError_ptr* p);
}
