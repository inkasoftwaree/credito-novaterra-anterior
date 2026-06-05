using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

using A = DocumentFormat.OpenXml.Drawing;
using PIC = DocumentFormat.OpenXml.Drawing.Pictures;

namespace Mozo.Comun.Helper.Util;

public class WordParameter
{
    #region Name

    /// <summary>
    ///     Gets or sets the Name of this WordParameter.
    /// </summary>
    public string Name { get; set; }

    #endregion


    #region Text

    /// <summary>
    ///     Gets or sets the Text of this WordParameter.
    /// </summary>
    public string Text { get; set; }

    #endregion


    #region Image

    /// <summary>
    ///     Gets or sets the Image of this WordParameter.
    /// </summary>
    public FileInfo Image { get; set; }

    #endregion
}

/// <summary>
///     Provides the business logic for WordTemplate class.
/// </summary>
/// <summary>
///     Provides the business logic for WordTemplate class.
/// </summary>
public class WordTemplate
{
    //public Form form;
    public string templatePath;

    public WordTemplate(string _pathTemplate)
    {
        templatePath = _pathTemplate;
        WordParameters = new List<WordParameter>();
        //this.form = form; //gets current DPI from form graphics
    }

    public List<WordParameter> WordParameters { get; set; }

    public void ParseTemplate()
    {
        using (var templateFile = File.Open(templatePath, FileMode.Open, FileAccess.Read)) //read our template
        {
            using (var stream = new MemoryStream())
            {
                templateFile.CopyTo(stream); //copy template

                using (var wordDoc = WordprocessingDocument.Open(stream, true)) //open word document
                {
                    foreach (var paragraph in
                             wordDoc.MainDocumentPart.Document.Descendants<Paragraph>()
                                 .ToList()) //loop through all paragraphs 
                    {
                        ReplaceImages(wordDoc, paragraph); //replace images

                        ReplaceText(paragraph); //replace text
                    }

                    wordDoc.MainDocumentPart.Document.Save(); //save document changes we've made
                }

                stream.Seek(0, SeekOrigin.Begin); //scroll to stream start point

                //return stream;
                //save file or overwrite it
                // var outPath = WordTemplate.GetRootPath() + @"\Output\DocumentOutput.docx";
                var outPath = "F:\\New folder\\DocumentOutput.docx";
                using (var fileStream = File.Create(outPath))
                {
                    stream.CopyTo(fileStream);
                }
            }
        }
    }

    /// <summary>
    ///     Replaces paragraph images
    /// </summary>
    /// <param name="wordDoc"></param>
    /// <param name="paragraph"></param>
    private void ReplaceImages(WordprocessingDocument wordDoc, Paragraph paragraph)
    {
        // get all images in paragraph
        var imagesToReplace = paragraph.Descendants<A.Blip>().ToList();

        if (imagesToReplace.Any())
        {
            var index = 0; //image index within paragraph

            //find all original image names in paragraph
            var paragraphImageNames = paragraph.Descendants<PIC.NonVisualDrawingProperties>().ToList();

            //check all images in the paragraph and replace them if it matches our parameter
            foreach (var imagePlaceHolder in paragraphImageNames)
            {
                //check if we have image parameter that matches paragraph image
                foreach (var param in WordParameters)
                    //replace it if found by original image name
                    if (param.Image != null && param.Image.Name.ToLower() == imagePlaceHolder.Name.Value.ToLower())
                    {
                        var imagePart =
                            wordDoc.MainDocumentPart.AddImagePart(ImagePartType.Jpeg); //add image to document
                        using (var imgStream = new FileStream(param.Image.FullName, FileMode.Open))
                        {
                            imagePart.FeedData(imgStream); //feed it with data
                        }

                        var relID = wordDoc.MainDocumentPart.GetIdOfPart(imagePart); // get relationship ID

                        imagesToReplace.Skip(index).First().Embed =
                            relID; //assign new relID, skip if this is another image in one paragraph
                    }

                index += 1;
            }
        }
    }


    /// <summary>
    ///     Replace all text placeholders in paragraph
    /// </summary>
    /// <param name="paragraph"></param>
    private void ReplaceText(Paragraph paragraph)
    {
        var parent = paragraph.Parent; //get parent element - to be used when removing placeholder
        //WordParameter dataParam = new WordParameter();
        List<WordParameter> WordParameterLst = new();
        if (ContainsParam(paragraph, ref WordParameterLst)) //check if paragraph is on our parameter list
        {
            //insert text line
            var param = CloneParaGraphWithStyles(paragraph, WordParameterLst); // create new param - preserve styles
            parent.InsertBefore(param, paragraph); //insert new element
            paragraph.Remove(); //delete placeholder


            ////insert text list
            //if (dataParam.Name.Contains("string[]")) //check if param is a list
            //{
            //    string[] arrayText = dataParam.Text.Split(Environment.NewLine.ToCharArray()); //in our case we split it into lines

            //    if (arrayText is IEnumerable) //enumerate if we can
            //    {
            //        foreach (string itemData in arrayText)
            //        {
            //            Paragraph bullet = CloneParaGraphWithStyles(paragraph, dataParam.Name, itemData);// create new param - preserve styles
            //            parent.InsertBefore(bullet, paragraph); //insert new element
            //        }
            //    }
            //    paragraph.Remove();//delete placeholder
            //}
            //else
            //{
            //    //insert text line
            //    Paragraph param = CloneParaGraphWithStyles(paragraph, dataParam.Name, dataParam.Text); // create new param - preserve styles
            //    parent.InsertBefore(param, paragraph);//insert new element

            //    paragraph.Remove();//delete placeholder
            //}
        }
    }


    ///// <summary>
    ///// Gets application root path
    ///// </summary>
    ///// <returns></returns>
    //public static string GetRootPath()
    //{
    //    string outputDir = Path.GetDirectoryName(Application.StartupPath);
    //    return new DirectoryInfo(outputDir + @"\images\").Parent.Parent.FullName;
    //}


    /// <summary>
    ///     Checks if process parameter to replace with text or image
    /// </summary>
    /// <param name="paragraph"></param>
    /// <returns></returns>
    public bool ContainsParam(Paragraph paragraph, ref List<WordParameter> WordParameterLst)
    {
        foreach (var param in WordParameters)
            if (!string.IsNullOrEmpty(param.Text) && paragraph.InnerText.ToLower().Contains(param.Name.ToLower()))
                WordParameterLst.Add(param);
        //dataParam = param;
        //return true;
        if (WordParameterLst.Count() > 0)
            return true;
        return false;
    }


    /// <summary>
    ///     Clones paragraph with styles
    /// </summary>
    /// <param name="sourceParagraph"></param>
    /// <param name="text"></param>
    /// <returns></returns>
    public static Paragraph
        CloneParaGraphWithStyles(Paragraph sourceParagraph,
            List<WordParameter> WordParameterLst) //  string paramKey, string text)
    {
        //  Paragraph param = CloneParaGraphWithStyles(paragraph, dataParam.Name, dataParam.Text, WordParameterLst); // create new param - preserve style
        var xmlSource = sourceParagraph.OuterXml;
        foreach (var dataParam in WordParameterLst)
            xmlSource = xmlSource.Replace(dataParam.Name.Trim(), dataParam.Text.Trim());


        return new Paragraph(xmlSource);
    }
}