using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Drawing;
using System.Text;

namespace FeedbackProtal.TagHelpers
{
    [HtmlTargetElement("star-rating")]
    public class StarRatingTagHelper : TagHelper
    {
        public int Rating { get; set; }
        public int Max { get; set; } = 5;

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "div";
            output.Attributes.SetAttribute("class", "star-rating");

            var content = "";
            for (int i = 1; i <= Max; i++)
            {
                content += i <= Rating ? "★ " : "☆ ";
            }

            output.Content.SetHtmlContent(content);
        }
    }
}