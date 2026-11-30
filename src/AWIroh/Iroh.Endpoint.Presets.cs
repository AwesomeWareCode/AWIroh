#pragma warning disable CS1591

namespace AWIroh.Endpoint.Presets;

/// <summary>
/// An empty preset that doesn't set anything on the builder.
/// </summary>
/// <remarks>
/// <para>
/// This doesn't set mandatory builder options, so using this in <c>Endpoint::bind(presets::Empty)</c> will always fail.
/// </para>
/// <para>
/// However, it can be useful, if you want control over all mandatory options yourself, by using <c>Endpoint::builder(presets::Empty)</c>.
/// </para>
/// <para>
/// If you prefer a minimal version that is guaranteed to work, see the <c>Minimal</c> preset.
/// </para>
/// </remarks>
public readonly struct Empty
{
}

/// <summary>
/// A preset that is almost empty, besides setting mandatory options.
/// </summary>
/// <remarks>
/// <para>
/// At the moment the only mandatory option to set on the endpoint builder is <c>Builder.CryptoProvider</c>. This preset makes a choice for that based on the current set of enabled features in iroh, which is why it's only available with the <c>tls-ring</c> or <c>tls-aws-lc-rs</c> feature flag.
/// </para>
/// <para>
/// It uses either ring or aws-lc-rs, depending on which feature is enabled on iroh (preferring ring if both are enabled).
/// </para>
/// </remarks>
public readonly struct Minimal
{
}

/// <summary>
/// Configures the endpoint to use the n0 defaults
/// </summary>
/// <remarks>
/// <para>
/// Currently this consists of
/// </para>
/// <list type="bullet">
/// <item><description>the DNS Address Lookup service.</description></item>
/// <item><description>the default relay servers provided by Number 0.</description></item>
/// <item><description>setting the <c>rustls.Crypto.CryptoProvider</c> to ring or aws-lc-rs, depending on which feature is enabled in iroh (preferring ring if both are enabled).</description></item>
/// </list>
/// <para>
/// Due to the last point, this preset is only available with the <c>tls-ring</c> or <c>tls-aws-lc-rs</c> feature enabled. If you want to set your own crypto provider, we recommend copying the implementation of this preset into your own and setting the appropriate crypto provider there.
/// </para>
/// <para>
/// The default address lookup service publishes to and resolves from the n0.computer dns server <c>iroh.link</c>.
/// </para>
/// <para>
/// This is equivalent to adding a <see cref="AWIroh.AddressLookup.Pkarr.PkarrPublisher"/>, a <see cref="AWIroh.AddressLookup.Pkarr.PkarrResolver"/>, and (outside browsers) a <see cref="AWIroh.AddressLookup.Dns.DnsAddressLookup"/>, all configured to use the n0.computer dns server.
/// </para>
/// <para>
/// This will by default use <c>N0_DNS_PKARR_RELAY_PROD</c>. When in tests, or when the <c>test-utils</c> feature is enabled, this will use the <c>N0_DNS_PKARR_RELAY_STAGING</c>.
/// </para>
/// </remarks>
public readonly struct N0
{
}

/// <summary>
/// Configures the endpoint to use the n0 defaults, but with relay mode disabled.
/// </summary>
/// <remarks>
/// <para>
/// Currently this consists of
/// </para>
/// <list type="bullet">
/// <item><description>setting <c>RelayMode::Disabled</c></description></item>
/// <item><description>the DNS Address Lookup service, that publishes IP addresses rather than relay urls.</description></item>
/// <item><description>setting the <c>rustls.Crypto.CryptoProvider</c> to ring or aws-lc-rs, depending on which feature is enabled in iroh (preferring ring if both are enabled).</description></item>
/// </list>
/// <para>
/// Due to the last point, this preset is only available with the <c>tls-ring</c> or <c>tls-aws-lc-rs</c> feature enabled. If you want to set your own crypto provider, we recommend copying the implementation of this preset into your own and setting the appropriate crypto provider there.
/// </para>
/// <para>
/// The default address lookup service publishes to and resolves from the n0.computer dns server <c>iroh.link</c>.
/// </para>
/// <para>
/// This is equivalent to adding a <see cref="AWIroh.AddressLookup.Pkarr.PkarrPublisher"/>, a <see cref="AWIroh.AddressLookup.Pkarr.PkarrResolver"/>, and (outside browsers) a <see cref="AWIroh.AddressLookup.Dns.DnsAddressLookup"/>, all configured to use the n0.computer dns server.
/// </para>
/// <para>
/// This will by default use <c>N0_DNS_PKARR_RELAY_PROD</c>. When in tests, or when the <c>test-utils</c> feature is enabled, this will use the <c>N0_DNS_PKARR_RELAY_STAGING</c>.
/// </para>
/// </remarks>
public readonly struct N0DisableRelay
{
}

/// <summary>
/// A reusable bundle of endpoint <see cref="AWIroh.Endpoint.Builder"/> configuration.
/// </summary>
public interface Preset
{
    /// <summary>
    /// Applies the configuration to the passed in <see cref="AWIroh.Endpoint.Builder"/>.
    /// </summary>
    global::AWIroh.Endpoint.Builder Apply(global::AWIroh.Endpoint.Builder @builder);
}

public sealed unsafe class PresetAdapter
{
    public PresetAdapter(global::AWIroh.Endpoint.Presets.Preset implementation)
    {
        Implementation = implementation ?? throw new global::System.ArgumentNullException(nameof(implementation));
    }

    public global::AWIroh.Endpoint.Presets.Preset Implementation { get; }

    internal IrohSys.iroh_endpoint_presets_Preset_VTable ToSys()
    {
        return new IrohSys.iroh_endpoint_presets_Preset_VTable
        {
            user = IrohSys.Callbacks.NewUser(Implementation),
            drop = &IrohSys.Callbacks.Drop,
            apply = &Cb_Apply,
        };
    }

    [global::System.Runtime.InteropServices.UnmanagedCallersOnly]
    private static void* Cb_Apply(void* user, IrohSys.iroh_endpoint_Builder** builder, void* reply)
    {
        nint __reply = (nint)reply;
        try
        {
            var __impl = IrohSys.Callbacks.Get<global::AWIroh.Endpoint.Presets.Preset>(user);
            ref var __builder_raw = ref *builder;
            var __builder = global::AWIroh.Endpoint.Builder.Take(ref __builder_raw);
            return IrohSys.Callbacks.Sync<global::AWIroh.Endpoint.Builder>(__reply, false, () => __impl.Apply(__builder), &Ok_Apply);
        }
        catch (global::System.Exception __e)
        {
            IrohSys.Callbacks.Fail(__reply, false, __e);
            return null;
        }
    }

    private static void Ok_Apply(nint reply, global::AWIroh.Endpoint.Builder v)
    {
        IrohSys.awiroh_reply((void*)reply, IrohSys.AWIROH_REPLY_OK, v.Release(), null);
    }
}
