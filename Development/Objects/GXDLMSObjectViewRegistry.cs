// --------------------------------------------------------------------------
// Gurux Ltd
//
// Copyright (c) Gurux Ltd.
//
// This file is part of Gurux Device Framework.
//
// Commit: $Format:%H$
// Date:   $Format:%cI$
//
// This software is available under either of the following licenses:
//
// 1. GNU General Public License, version 2 only (GPL-2.0-only).
//    See the LICENSE file included with this distribution.
//
// 2. A commercial license granted by Gurux Ltd under a separate written
//    agreement. Use under this option requires a valid commercial license
//    and is governed by the terms of that agreement.
//
// If you have not obtained a commercial license from Gurux Ltd,
// use of this software is governed by GPL-2.0-only.
//
// Commercial licensing: https://www.gurux.fi/
//
// SPDX-License-Identifier: GPL-2.0-only OR LicenseRef-Gurux-Commercial
// --------------------------------------------------------------------------

using System.Diagnostics.CodeAnalysis;
using Gurux.DLMS.Objects;
using Gurux.DLMS.Objects.Italy;
namespace Gurux.DLMS.UI.Components.Objects;
/// <summary>Explicit view references also preserve components in trimmed mobile applications.</summary>
public static class GXDLMSObjectViewRegistry
{
    /// <summary>Roots dynamic component constructors and parameters in trimmed applications.</summary>
    [return: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
    private static Type Preserve<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TView>() => typeof(TView);

    /// <summary>Maps supported DLMS object types to their editor component types.</summary>
    private static readonly IReadOnlyDictionary<Type, Type> _views = new Dictionary<Type, Type>
    {
        [typeof(GXDLMSAccount)] = Preserve<GXAccountView>(),
        [typeof(GXDLMSActionSchedule)] = Preserve<GXActionScheduleView>(),
        [typeof(GXDLMSActivityCalendar)] = Preserve<GXActivityCalendarView>(),
        [typeof(GXDLMSArbitrator)] = Preserve<GXArbitratorView>(),
        [typeof(GXDLMSArrayManager)] = Preserve<GXArrayManagerView>(),
        [typeof(GXDLMSAssociationLogicalName)] = Preserve<GXAssociationLogicalNameView>(),
        [typeof(GXDLMSAssociationShortName)] = Preserve<GXAssociationShortNameView>(),
        [typeof(GXDLMSAutoAnswer)] = Preserve<GXDLMSAutoAnswerView>(),
        [typeof(GXDLMSAutoConnect)] = Preserve<GXDLMSAutoConnectView>(),
        [typeof(GXDLMSCharge)] = Preserve<GXChargeView>(),
        [typeof(GXDLMSClock)] = Preserve<GXClockView>(),
        [typeof(GXDLMSCoAPDiagnostic)] = Preserve<GXCoAPDiagnosticView>(),
        [typeof(GXDLMSCoAPSetup)] = Preserve<GXCoAPSetupView>(),
        [typeof(GXDLMSCommunicationPortProtection)] = Preserve<GXCommunicationPortProtectionView>(),
        [typeof(GXDLMSCompactData)] = Preserve<GXCompactDataView>(),
        [typeof(GXDLMSCredit)] = Preserve<GXCreditView>(),
        [typeof(GXDLMSData)] = Preserve<GXDLMSDataView>(),
        [typeof(GXDLMSDataProtection)] = Preserve<GXDataProtectionView>(),
        [typeof(GXDLMSDemandRegister)] = Preserve<GXDemandRegisterView>(),
        [typeof(GXDLMSDisconnectControl)] = Preserve<GXDisconnectControlView>(),
        [typeof(GXDLMSExtendedRegister)] = Preserve<GXExtendedRegisterView>(),
        [typeof(GXDLMSFunctionControl)] = Preserve<GXFunctionControlView>(),
        [typeof(GXDLMSG3Plc6LoWPan)] = Preserve<GXDLMSG3Plc6LoWPanView>(),
        [typeof(GXDLMSG3PlcMacLayerCounters)] = Preserve<GXDLMSG3PlcMacLayerCountersView>(),
        [typeof(GXDLMSG3PlcMacSetup)] = Preserve<GXDLMSG3PlcMacSetupView>(),
        [typeof(GXDLMSGprsSetup)] = Preserve<GXDLMSGprsSetupView>(),
        [typeof(GXDLMSGSMDiagnostic)] = Preserve<GXDLMSGSMDiagnosticView>(),
        [typeof(GXDLMSHdlcSetup)] = Preserve<GXDLMSHdlcSetupView>(),
        [typeof(GXDLMSIECLocalPortSetup)] = Preserve<GXDLMSIECLocalPortSetupView>(),
        [typeof(GXDLMSIecTwistedPairSetup)] = Preserve<GXDLMSIecTwistedPairSetupView>(),
        [typeof(GXDLMSImageTransfer)] = Preserve<GXImageTransferView>(),
        [typeof(GXDLMSIp4Setup)] = Preserve<GXDLMSIp4SetupView>(),
        [typeof(GXDLMSIp6Setup)] = Preserve<GXDLMSIp6SetupView>(),
        [typeof(GXDLMSLimiter)] = Preserve<GXLimiterView>(),
        [typeof(GXDLMSLlcSscsSetup)] = Preserve<GXDLMSLlcSscsSetupView>(),
        [typeof(GXDLMSMacAddressSetup)] = Preserve<GXDLMSMacAddressSetupView>(),
        [typeof(GXDLMSMBusClient)] = Preserve<GXMBusClientView>(),
        [typeof(GXDLMSMBusDiagnostic)] = Preserve<GXDLMSMBusDiagnosticView>(),
        [typeof(GXDLMSMBusMasterPortSetup)] = Preserve<GXDLMSMBusMasterPortSetupView>(),
        [typeof(GXDLMSMBusPortSetup)] = Preserve<GXMBusPortSetupView>(),
        [typeof(GXDLMSMBusSlavePortSetup)] = Preserve<GXDLMSMBusSlavePortSetupView>(),
        [typeof(GXDLMSModemConfiguration)] = Preserve<GXDLMSModemConfigurationView>(),
        [typeof(GXDLMSNtpSetup)] = Preserve<GXDLMSNtpSetupView>(),
        [typeof(GXDLMSParameterMonitor)] = Preserve<GXParameterMonitorView>(),
        [typeof(GXDLMSPppSetup)] = Preserve<GXDLMSPppSetupView>(),
        [typeof(GXDLMSPrimeNbOfdmPlcApplicationsIdentification)] = Preserve<GXDLMSPrimeNbOfdmPlcApplicationsIdentificationView>(),
        [typeof(GXDLMSPrimeNbOfdmPlcMacCounters)] = Preserve<GXDLMSPrimeNbOfdmPlcMacCountersView>(),
        [typeof(GXDLMSPrimeNbOfdmPlcMacFunctionalParameters)] = Preserve<GXDLMSPrimeNbOfdmPlcMacFunctionalParametersView>(),
        [typeof(GXDLMSPrimeNbOfdmPlcMacNetworkAdministrationData)] = Preserve<GXDLMSPrimeNbOfdmPlcMacNetworkAdministrationDataView>(),
        [typeof(GXDLMSPrimeNbOfdmPlcMacSetup)] = Preserve<GXDLMSPrimeNbOfdmPlcMacSetupView>(),
        [typeof(GXDLMSPrimeNbOfdmPlcPhysicalLayerCounters)] = Preserve<GXDLMSPrimeNbOfdmPlcPhysicalLayerCountersView>(),
        [typeof(GXDLMSProfileGeneric)] = Preserve<GXProfileGenericView>(),
        [typeof(GXDLMSPushSetup)] = Preserve<GXPushSetupView>(),
        [typeof(GXDLMSRegister)] = Preserve<GXDLMSRegisterView>(),
        [typeof(GXDLMSRegisterActivation)] = Preserve<GXRegisterActivationView>(),
        [typeof(GXDLMSRegisterMonitor)] = Preserve<GXRegisterMonitorView>(),
        [typeof(GXDLMSSapAssignment)] = Preserve<GXSapAssignmentView>(),
        [typeof(GXDLMSSchedule)] = Preserve<GXScheduleView>(),
        [typeof(GXDLMSScriptTable)] = Preserve<GXScriptTableView>(),
        [typeof(GXDLMSSecuritySetup)] = Preserve<GXSecuritySetupView>(),
        [typeof(GXDLMSSFSKActiveInitiator)] = Preserve<GXDLMSSFSKActiveInitiatorView>(),
        [typeof(GXDLMSSFSKMacCounters)] = Preserve<GXDLMSSFSKMacCountersView>(),
        [typeof(GXDLMSSFSKMacSynchronizationTimeouts)] = Preserve<GXDLMSSFSKMacSynchronizationTimeoutsView>(),
        [typeof(GXDLMSSFSKPhyMacSetUp)] = Preserve<GXDLMSSFSKPhyMacSetUpView>(),
        [typeof(GXDLMSSpecialDaysTable)] = Preserve<GXSpecialDaysTableView>(),
        [typeof(GXDLMSTariffPlan)] = Preserve<GXTariffPlanView>(),
        [typeof(GXDLMSTcpUdpSetup)] = Preserve<GXDLMSTcpUdpSetupView>(),
        [typeof(GXDLMSTokenGateway)] = Preserve<GXTokenGatewayView>(),
        [typeof(GXDLMSUtilityTables)] = Preserve<GXUtilityTablesView>(),
        [typeof(GXDLMSWirelessModeQchannel)] = Preserve<GXDLMSWirelessModeQchannelView>(),
        [typeof(GXDLMSAttestation)] = Preserve<GXDLMSAttestationView>(),
        [typeof(GXDLMSG3PlcHybrid6LoWPANAdaptationLayerSetup)] = Preserve<GXDLMSG3PlcHybrid6LoWPANAdaptationLayerSetupView>(),
        [typeof(GXDLMSG3PlcHybridRfMacLayerCounters)] = Preserve<GXDLMSG3PlcHybridRfMacLayerCountersView>(),
        [typeof(GXDLMSG3PlcHybridRfMacSetup)] = Preserve<GXDLMSG3PlcHybridRfMacSetupView>(),
        [typeof(GXDLMSHsplcCpasSetup)] = Preserve<GXDLMSHsplcCpasSetupView>(),
        [typeof(GXDLMSHsplcHdlcSsasSetup)] = Preserve<GXDLMSHsplcHdlcSsasSetupView>(),
        [typeof(GXDLMSHsplcIpSsasSetup)] = Preserve<GXDLMSHsplcIpSsasSetupView>(),
        [typeof(GXDLMSHsplcMacSetup)] = Preserve<GXDLMSHsplcMacSetupView>(),
        [typeof(GXDLMSIec61334432LlcSetup)] = Preserve<GXDLMSIec61334432LlcSetupView>(),
        [typeof(GXDLMSIEC6205541Attributes)] = Preserve<GXDLMSIEC6205541AttributesView>(),
        [typeof(GXDLMSIsoIec14908Diagnostic)] = Preserve<GXDLMSIsoIec14908DiagnosticView>(),
        [typeof(GXDLMSIsoIec14908Identification)] = Preserve<GXDLMSIsoIec14908IdentificationView>(),
        [typeof(GXDLMSIsoIec14908ProtocolSetup)] = Preserve<GXDLMSIsoIec14908ProtocolSetupView>(),
        [typeof(GXDLMSIsoIec14908Status)] = Preserve<GXDLMSIsoIec14908StatusView>(),
        [typeof(GXDLMSLoRaWanDiagnostic)] = Preserve<GXDLMSLoRaWanDiagnosticView>(),
        [typeof(GXDLMSLoRaWanSetup)] = Preserve<GXDLMSLoRaWanSetupView>(),
        [typeof(GXDLMSLteMonitoring)] = Preserve<GXDLMSLteMonitoringView>(),
        [typeof(GXDLMSMeasurementDataMonitoring)] = Preserve<GXDLMSMeasurementDataMonitoringView>(),
        [typeof(GXDLMSMplDiagnostic)] = Preserve<GXDLMSMplDiagnosticView>(),
        [typeof(GXDLMSRegisterTable)] = Preserve<GXDLMSRegisterTableView>(),
        [typeof(GXDLMSRplDiagnostic)] = Preserve<GXDLMSRplDiagnosticView>(),
        [typeof(GXDLMSSchcLpwanDiagnostic)] = Preserve<GXDLMSSchcLpwanDiagnosticView>(),
        [typeof(GXDLMSSchcLpwanSetup)] = Preserve<GXDLMSSchcLpwanSetupView>(),
        [typeof(GXDLMSSensorManager)] = Preserve<GXDLMSSensorManagerView>(),
        [typeof(GXDLMSSFSKReportingSystemList)] = Preserve<GXDLMSSFSKReportingSystemListView>(),
        [typeof(GXDLMSSmtpSetup)] = Preserve<GXDLMSSmtpSetupView>(),
        [typeof(GXDLMSStatusMapping)] = Preserve<GXDLMSStatusMappingView>(),
        [typeof(GXDLMSWiSunDiagnostic)] = Preserve<GXDLMSWiSunDiagnosticView>(),
        [typeof(GXDLMSWiSunSetup)] = Preserve<GXDLMSWiSunSetupView>(),
        [typeof(GXDLMSZigBeeNetworkControl)] = Preserve<GXDLMSZigBeeNetworkControlView>(),
        [typeof(GXDLMSZigBeeSasApsFragmentation)] = Preserve<GXDLMSZigBeeSasApsFragmentationView>(),
        [typeof(GXDLMSZigBeeSasJoin)] = Preserve<GXDLMSZigBeeSasJoinView>(),
        [typeof(GXDLMSZigBeeSasStartup)] = Preserve<GXDLMSZigBeeSasStartupView>(),
        [typeof(GXDLMSZigBeeTunnelSetup)] = Preserve<GXDLMSZigBeeTunnelSetupView>(),
    };
    /// <summary>Finds the view component for an object, using the generic view when supported.</summary>
    /// <param name="target">The object to display.</param>
    /// <returns>The matching component type, or null when no view is available.</returns>
    [return: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
    [UnconditionalSuppressMessage("Trimming", "IL2073", Justification = "Every dictionary value and fallback is rooted by Preserve<TView>; Dictionary cannot express annotations on its Type values.")]
    public static Type? GetViewType(GXDLMSObject target)
    {
        if (target is GXDLMSData && target.LogicalName == GXDLMSUnixTimeView.UnixTimeLogicalName)
        {
            return Preserve<GXDLMSUnixTimeView>();
        }

        return _views.GetValueOrDefault(target.GetType()) ?? (target is IGXDLMSBase ? Preserve<GXGenericObjectView>() : null);
    }
}
