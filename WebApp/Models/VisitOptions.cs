using System;

namespace WebApp.Models
{
    public class VisitOptions
    {
        /// <summary>
        /// Gets or sets the action to be executed after the visit.
        /// </summary>
        public Action OnAfterVisit { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to overwrite the visit.
        /// </summary>
        public bool Overwrite { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="VisitOptions"/> class.
        /// </summary>
        /// <param name="onAfterVisit">The action to execute after visit.</param>
        /// <param name="overwrite">Whether to overwrite the visit.</param>
        public VisitOptions(Action onAfterVisit, bool overwrite)
        {
            OnAfterVisit = onAfterVisit;
            Overwrite = overwrite;
        }
    }
}
