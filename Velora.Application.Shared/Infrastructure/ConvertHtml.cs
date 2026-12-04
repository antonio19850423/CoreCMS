using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Velora.Application.Shared.Infrastructure
{
    public static class ConvertHtml
    {
        public static string? ConvertH1ToH2(string? html)
        {
            if (string.IsNullOrWhiteSpace(html))
                return html;

            var doc = new HtmlAgilityPack.HtmlDocument();
            doc.LoadHtml(html);

            var h1Nodes = doc.DocumentNode.SelectNodes("//h1");

            if (h1Nodes == null)
                return html;

            foreach (var node in h1Nodes)
                node.Name = "h2";

            return doc.DocumentNode.InnerHtml;
        }
    }
}
