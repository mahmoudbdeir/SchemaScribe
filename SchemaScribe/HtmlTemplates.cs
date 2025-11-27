namespace SchemaScribe;

internal static class HtmlTemplates
{
    internal const string HtmlTableTemplate = @"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1"">
    <link href=""https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css"" rel=""stylesheet"">
</head>
<body>
<table class=""table table-bordered table-striped table-hover"">
{{rows}}
</table></body></html>
<footer style=""margin-top:40px; text-align:center; font-size:0.9rem; opacity:0.7;"">
    Programmed with love in Beirut ❤️
</footer>

";
}