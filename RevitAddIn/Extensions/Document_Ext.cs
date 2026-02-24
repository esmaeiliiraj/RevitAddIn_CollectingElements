using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevitAddIn.Extensions
{
    public static class Document_Ext
    {
        /// <summary>
        /// Constructs a new FilteredElementCollelctor
        /// </summary>
        /// <param name="doc">The document (extended)</param>
        /// <returns></returns>
        public static FilteredElementCollector Ext_Collector(this Document doc)
        {
            return new FilteredElementCollector(doc);
        }

        /// <summary>
        /// Constructs a new FilteredElementCollelctor
        /// </summary>
        /// <param name="doc">The document (extended)</param>
        /// <param name="view">The view to collect elements from.</param>
        /// <returns></returns>
        public static FilteredElementCollector Ext_Collector(this Document doc, View view)
        {

            return new FilteredElementCollector(doc, view.Id);
        }

        /// <summary>
        /// Collecting sheets in the document
        /// </summary>
        /// <param name="doc">The document (extended)</param>
        /// <param name="sorted">Sorting the sheets</param>
        /// <param name="includePlaceholders">Including placeholders</param>
        /// <returns></returns>
        public static List<ViewSheet> Ext_GetSheets(this Document doc, bool sorted = true, bool includePlaceholders = false)
        {
            // Collect our sheets
            var sheets = doc.Ext_Collector()
                .OfClass(typeof(ViewSheet))
                .Cast<ViewSheet>()
                .ToList();

            // Filter out placeholders if desired
            if (!includePlaceholders)
            {
                sheets = sheets
                    .Where(s => !s.IsPlaceholder)
                    .ToList();
            }

            // Return elements, optional sorting
            if (sorted)
            {
                return sheets
                    .OrderBy(s => s.SheetNumber)
                    .ToList();
            }
            else
            {
                return sheets;
            }
        }

        /// <summary>
        /// Collecting revisions in the document.
        /// </summary>
        /// <param name="doc">The document (extended)</param>
        /// <param name="sorted">Sorting the revisions</param>
        /// <returns></returns>
        public static List<Revision> Ext_GetRevisions(this Document doc, bool sorted = true)
        {
            // Collect our revisions
            var revisions = doc.Ext_Collector()
                .OfClass(typeof(Revision))
                .Cast<Revision>()
                .ToList();

            // Return elements, optional sorting
            if (sorted)
            {
                return revisions
                    .OrderBy(r => r.SequenceNumber)
                    .ToList();
            }
            else
            {
                return revisions;
            }

        }
    }
}
