using DocSharp.Binary.DocFileFormat;
using DocSharp.Binary.OpenXmlLib;
using DocSharp.Binary.OpenXmlLib.PresentationML;
using DocSharp.Binary.OpenXmlLib.SpreadsheetML;
using DocSharp.Binary.OpenXmlLib.WordprocessingML;
using DocSharp.Binary.PptFileFormat;
using DocSharp.Binary.Spreadsheet.XlsFileFormat;
using DocSharp.Binary.StructuredStorage.Reader;

namespace LibraryWorld.wit.exports.example.converter;

public class OperationsImpl : IOperations
{
    public static IOperations.ConvertResult Convert(string inputFileName, byte[] inputBytes)
    {
        var inputExt = Path.GetExtension(inputFileName);

        using var inputStream = new MemoryStream(inputBytes, writable: false);
        using var reader = new StructuredStorageReader(inputStream);
        using var outputStream = new MemoryStream(inputBytes.Length);

        string outputExt;
        string outputContentType;

        if (inputExt.Equals(".doc", StringComparison.OrdinalIgnoreCase))
        {
            ConvertWord(reader, outputStream, WordprocessingDocumentType.Document);
            outputExt = ".docx";
            outputContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
        }
        else if (inputExt.Equals(".dot", StringComparison.OrdinalIgnoreCase))
        {
            ConvertWord(reader, outputStream, WordprocessingDocumentType.Template);
            outputExt = ".dotx";
            outputContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.template";
        }
        else if (inputExt.Equals(".xls", StringComparison.OrdinalIgnoreCase))
        {
            ConvertSpreadsheet(reader, outputStream, SpreadsheetDocumentType.Workbook);
            outputExt = ".xlsx";
            outputContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        }
        else if (inputExt.Equals(".xlt", StringComparison.OrdinalIgnoreCase))
        {
            ConvertSpreadsheet(reader, outputStream, SpreadsheetDocumentType.Template);
            outputExt = ".xltx";
            outputContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.template";
        }
        else if (inputExt.Equals(".ppt", StringComparison.OrdinalIgnoreCase))
        {
            ConvertPresentation(reader, outputStream, PresentationDocumentType.Presentation);
            outputExt = ".pptx";
            outputContentType = "application/vnd.openxmlformats-officedocument.presentationml.presentation";
        }
        else if (inputExt.Equals(".pps", StringComparison.OrdinalIgnoreCase))
        {
            ConvertPresentation(reader, outputStream, PresentationDocumentType.Slideshow);
            outputExt = ".ppsx";
            outputContentType = "application/vnd.openxmlformats-officedocument.presentationml.slideshow";
        }
        else if (inputExt.Equals(".pot", StringComparison.OrdinalIgnoreCase))
        {
            ConvertPresentation(reader, outputStream, PresentationDocumentType.Template);
            outputExt = ".potx";
            outputContentType = "application/vnd.openxmlformats-officedocument.presentationml.template";
        }
        else
        {
            return new IOperations.ConvertResult([], string.Empty, string.Empty);
        }

        var output = outputStream.ToArray();
        var outputFileName = Path.GetFileNameWithoutExtension(inputFileName) + outputExt;

        return new IOperations.ConvertResult(output, outputContentType, outputFileName);
    }

    private static void ConvertWord(StructuredStorageReader reader, Stream output, WordprocessingDocumentType type)
    {
        var doc = new WordDocument(reader);
        using var docx = WordprocessingDocument.Create(output, type);
        DocSharp.Binary.WordprocessingMLMapping.Converter.Convert(doc, docx);
    }

    private static void ConvertSpreadsheet(StructuredStorageReader reader, Stream output, SpreadsheetDocumentType type)
    {
        var xls = new XlsDocument(reader);
        using var xlsx = SpreadsheetDocument.Create(output, type);
        DocSharp.Binary.SpreadsheetMLMapping.Converter.Convert(xls, xlsx);
    }

    private static void ConvertPresentation(StructuredStorageReader reader, Stream output, PresentationDocumentType type)
    {
        var ppt = new PowerpointDocument(reader);
        using var pptx = PresentationDocument.Create(output, type);
        DocSharp.Binary.PresentationMLMapping.Converter.Convert(ppt, pptx);
    }
}