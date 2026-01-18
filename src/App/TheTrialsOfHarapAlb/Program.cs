// =============================================================================
// The Trials of Harap-Alb - Application Entry Point
// =============================================================================
// A Windows Forms game based on the Romanian fairy tale "Harap-Alb" by Ion Creangă.
// Players navigate through various trials inspired by the story's challenges.
// =============================================================================

using System;
using System.Windows.Forms;

namespace TheTrialsOfHarapAlb
{
    /// <summary>
    /// Application entry point for "The Trials of Harap-Alb" game.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// Configures visual styles and launches the main launcher form.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            // Enable modern Windows visual styles for controls
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Start the application with the main launcher form
            Application.Run(new TheTrialsForm());
        }
    }
}
