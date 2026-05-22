# Encapsulation
तपाईंको VB.NET कोडमा भएका साना गल्तीहरूलाई सुधारेर, मैले तल नेपालीमा व्याख्यासहित सही कोड राखिदिएको छु।

### सही गरिएको कोड (Corrected Code)

```vb
Public Class Form1
    ' १. Variable को नाम मिलाइयो (स्पेस हटाइयो र सानो-ठूलो अक्षर एउटै बनाइयो)
    Private _colorName As String

    Public Property ColorName As String
        Get
            Return _colorName
        End Get
        Set(ByVal value As String)
            ' २. यदि टेक्स्टबक्स खाली छ वा स्पेस मात्र छ भने "Black" राख्ने
            If String.IsNullOrWhiteSpace(value) Then
                _colorName = "Black"
            Else
                _colorName = value
            End If
        End Set
    End Property

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' यहाँ केही लेख्नु पर्दैन, खाली छोड्दा हुन्छ
    End Sub

    Private Sub ButtonSetcolor_Click(sender As Object, e As EventArgs) Handles ButtonSetcolor.Click
        ' बटन थिच्दा टेक्स्टबक्सको रङ प्रोपर्टीमा जान्छ र लेभलको अक्षरको रङ बदलिन्छ
        ColorName = TextBoxColor.Text
        LabelColorResult.ForeColor = Color.FromName(ColorName)
    End Sub

End Class ' ३. End Sub र End Class लाई अलग-अलग लाइनमा राखियो

```

---

### के-के कुराहरू सुधारिए? (Key Corrections)

1. **स्पेस र अक्षरको गल्ती (Typo Fix):**
तपाईंको कोडमा सुरुमा Private _ colorName (स्पेस भएको) र पछि _colorname (सानो 'n' भएको) थियो। त्यसलाई मिलाएर _colorName बनाइएको छ।
2. **खाली ठाउँको जाँच (String Handle):**
value = "" को सट्टा String.IsNullOrWhiteSpace(value) प्रयोग गरिएको छ। यसले गर्दा प्रयोगकर्ताले गल्तीले स्पेस मात्र थिचेर खाली छोडे पनि कोडले त्यसलाई समात्छ र रङलाई "Black" बनाइदिन्छ।
3. **लास्टको लाइन (Syntax Error Fix):**
तपाईंको कोडको अन्तिममा End SubEnd Class सँगै जोडिएको थियो, जसले गर्दा एरर (Error) आउँथ्यो। त्यसलाई छुट्टाछुट्टै लाइनमा End Sub र End Class गरेर मिलाइएको छ।
