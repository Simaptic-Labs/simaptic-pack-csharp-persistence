//------------------------------------------------------------------------------
// Inlined resources for standalone compilation (no .resx / ResourceManager).
// Generated from the upstream Resources.resx (English).
//------------------------------------------------------------------------------

namespace Microsoft.Win32.TaskScheduler.Properties {
    using System;
    using System.Reflection;

    [global::System.CodeDom.Compiler.GeneratedCodeAttribute("InlineResGen", "1.0.0.0")]
    [global::System.Diagnostics.DebuggerNonUserCodeAttribute()]
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    internal class Resources {
        internal static InlineResourceManager ResourceManager { get; } = new InlineResourceManager();

        internal class InlineResourceManager {
            public string GetString(string name) {
                var prop = typeof(Resources).GetProperty(name, BindingFlags.Static | BindingFlags.NonPublic);
                return prop != null ? (string)prop.GetValue(null) : name;
            }
        }
        internal static string ActionTypeComHandler { get { return "Call a COM object"; } }
        internal static string ActionTypeExecute { get { return "Start a program"; } }
        internal static string ActionTypeSendEmail { get { return "Send an e-mail"; } }
        internal static string ActionTypeShowMessage { get { return "Display a message"; } }
        internal static string ComHandlerAction { get { return "{3} {0:P}"; } }
        internal static string DOWAllDays { get { return "every day"; } }
        internal static string EmailAction { get { return "{1} {0}"; } }
        internal static string EndSentence { get { return "."; } }
        internal static string Error_TriggerEndBeforeStart { get { return "The date and time a trigger expires must be later than the time it starts or is activated."; } }
        internal static string ExecAction { get { return "{0} {1}"; } }
        internal static string HyphenSeparator { get { return "-"; } }
        internal static string ListSeparator { get { return ","; } }
        internal static string MOYAllMonths { get { return "every month"; } }
        internal static string MultipleActions { get { return "Multiple actions defined"; } }
        internal static string MultipleTriggers { get { return "Multiple triggers defined"; } }
        internal static string ShowMessageAction { get { return "{0}"; } }
        internal static string TaskDefaultPrincipal { get { return "Author"; } }
        internal static string TaskStateDisabled { get { return "Disabled"; } }
        internal static string TaskStateQueued { get { return "Queued"; } }
        internal static string TaskStateReady { get { return "Ready"; } }
        internal static string TaskStateRunning { get { return "Running"; } }
        internal static string TaskStateUnknown { get { return "Unknown"; } }
        internal static string TriggerAnyUser { get { return "any user"; } }
        internal static string TriggerBoot1 { get { return "At system startup"; } }
        internal static string TriggerCustom1 { get { return "Custom Trigger"; } }
        internal static string TriggerDaily1 { get { return "At {0:t} every day"; } }
        internal static string TriggerDaily2 { get { return "At {0:t} every {1} days"; } }
        internal static string TriggerDuration0 { get { return "indefinitely"; } }
        internal static string TriggerDurationNot0 { get { return "for a duration of {0}"; } }
        internal static string TriggerDurationNot0Short { get { return "for {0}"; } }
        internal static string TriggerEndBoundary { get { return "Trigger expires at {0:G}."; } }
        internal static string TriggerEvent1 { get { return "Custom event filter"; } }
        internal static string TriggerEventBasic1 { get { return "On event - Log: {0}"; } }
        internal static string TriggerEventBasic2 { get { return ", Source: {0}"; } }
        internal static string TriggerEventBasic3 { get { return ", EventID: {0}"; } }
        internal static string TriggerIdle1 { get { return "When computer is idle"; } }
        internal static string TriggerLogon1 { get { return "At log on of {0}"; } }
        internal static string TriggerMonthly1 { get { return "At {0:t} on day {1} of {2}, starting {0:d}"; } }
        internal static string TriggerMonthlyDOW1 { get { return "At {0:t} on {1} {2:f} each {3}, starting {0:d}"; } }
        internal static string TriggerRegistration1 { get { return "When the task is created or modified"; } }
        internal static string TriggerRepetition { get { return "After triggered, repeat every {0} {1}."; } }
        internal static string TriggerRepetitionShort { get { return "Every {0} {1}."; } }
        internal static string TriggerSessionConsoleConnect { get { return "On local connection to {0}."; } }
        internal static string TriggerSessionConsoleDisconnect { get { return "On local disconnect from {0}."; } }
        internal static string TriggerSessionRemoteConnect { get { return "On remote connection to {0}."; } }
        internal static string TriggerSessionRemoteDisconnect { get { return "On remote disconnect from {0}."; } }
        internal static string TriggerSessionSessionLock { get { return "On workstation lock of {0}."; } }
        internal static string TriggerSessionSessionUnlock { get { return "On workstation unlock of {0}."; } }
        internal static string TriggerSessionUserSession { get { return "user session of {0}"; } }
        internal static string TriggerTime1 { get { return "At {0:t} on {0:d}"; } }
        internal static string TriggerTypeBoot { get { return "At startup"; } }
        internal static string TriggerTypeCustom { get { return "Custom Trigger"; } }
        internal static string TriggerTypeDaily { get { return "Daily"; } }
        internal static string TriggerTypeEvent { get { return "On an event"; } }
        internal static string TriggerTypeIdle { get { return "On idle"; } }
        internal static string TriggerTypeLogon { get { return "At log on"; } }
        internal static string TriggerTypeMonthly { get { return "Monthly"; } }
        internal static string TriggerTypeMonthlyDOW { get { return "Monthly"; } }
        internal static string TriggerTypeRegistration { get { return "At task creation/modification"; } }
        internal static string TriggerTypeSessionStateChange { get { return "On state change"; } }
        internal static string TriggerTypeTime { get { return "One time"; } }
        internal static string TriggerTypeWeekly { get { return "Weekly"; } }
        internal static string TriggerWeekly1Week { get { return "At {0:t} every {1} of every week, starting {0:d}"; } }
        internal static string TriggerWeeklyMultWeeks { get { return "At {0:t} every {1} of every {2} weeks, starting {0:d}"; } }
        internal static string WWAllWeeks { get { return "every"; } }
        internal static string WWFifthWeek { get { return "fifth"; } }
        internal static string WWFirstWeek { get { return "first"; } }
        internal static string WWFourthWeek { get { return "fourth"; } }
        internal static string WWLastWeek { get { return "last"; } }
        internal static string WWSecondWeek { get { return "second"; } }
        internal static string WWThirdWeek { get { return "third"; } }
    }
}
