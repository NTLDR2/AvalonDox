using System;
using System.Resources;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Markup;

// Setting ComVisible to false makes the types in this assembly not visible 
// to COM components.  If you need to access a type in this assembly from 
// COM, set the ComVisible attribute to true on that type.
[assembly: ComVisible(false)]
[assembly: CLSCompliant(true)]
[assembly: Guid("c4091a01-6e5b-4b28-a731-9f82d41e6b01")]

// Neutral English resources are embedded directly in the main assembly; localized cultures use satellite assemblies.
[assembly: NeutralResourcesLanguage("en-US", UltimateResourceFallbackLocation.MainAssembly)]
[assembly: ThemeInfo(
	ResourceDictionaryLocation.None, // where theme specific resource dictionaries are located
									 // (used if a resource is not found in the page, 
									 // or application resource dictionaries)
	ResourceDictionaryLocation.SourceAssembly) // where the generic resource dictionary is located
											  // (used if a resource is not found in the page, 
											  // app, or any theme specific resource dictionaries)
]

[assembly: XmlnsPrefix("https://github.com/NTLDR2/AvalonDox", "avalonDox")]
[assembly: XmlnsDefinition("https://github.com/NTLDR2/AvalonDox", "AvalonDox")]
[assembly: XmlnsDefinition("https://github.com/NTLDR2/AvalonDox", "AvalonDox.Controls")]
[assembly: XmlnsDefinition("https://github.com/NTLDR2/AvalonDox", "AvalonDox.Converters")]
[assembly: XmlnsDefinition("https://github.com/NTLDR2/AvalonDox", "AvalonDox.Layout")]
[assembly: XmlnsDefinition("https://github.com/NTLDR2/AvalonDox", "AvalonDox.Themes")]
[assembly: XmlnsDefinition("https://github.com/NTLDR2/AvalonDox", "AvalonDox.Themes.Type1Legacy")]