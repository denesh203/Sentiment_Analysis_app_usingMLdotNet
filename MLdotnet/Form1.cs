using System;
using System.Collections.Generic;
using System.Windows.Forms; // Required for Windows Forms
using Microsoft.ML;
using Microsoft.ML.Data;

namespace MLdotnet
{
    public partial class Form1 : Form
    {
        private MLContext _mlContext;
        private PredictionEngine<SentimentData, SentimentPrediction> _predictionEngine;

        // Define UI controls (If you didn't drag them in Designer, this creates them via code)
        //private TextBox txtInput;
        //private Button btnPredict;
        //private Label lblResult;


        public class SentimentData
        {
            [LoadColumn(0)] public string Text { get; set; }
            [LoadColumn(1)] public bool Label { get; set; } // true = Positive, false = Negative
        }
        public class SentimentPrediction : SentimentData
        {
            [ColumnName("PredictedLabel")]
            public bool Prediction { get; set; }
            public float Probability { get; set; }
            public float Score { get; set; }
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                TrainModel();
                lblResult.Text = "Model Trained! Type a sentence and click Predict.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error training model: " + ex.Message);
            }
        }
        private void TrainModel()
        {
            _mlContext = new MLContext();

            // Step 1: Load Data
            var trainingData = new List<SentimentData>
            {
                new SentimentData { Text = "This is a great product", Label = true },
                new SentimentData { Text = "I love this software", Label = true },
                new SentimentData { Text = "The user interface is amazing", Label = true },
                new SentimentData { Text = "Best experience ever", Label = true },
                new SentimentData { Text = "This is terrible", Label = false },
                new SentimentData { Text = "I hate this bug", Label = false },
                new SentimentData { Text = "Very poor quality", Label = false },
                new SentimentData { Text = "Do not buy this", Label = false }
            };

            IDataView dataView = _mlContext.Data.LoadFromEnumerable(trainingData);

            // Step 2: Build Pipeline
            var pipeline = _mlContext.Transforms.Text.FeaturizeText(outputColumnName: "Features", inputColumnName: nameof(SentimentData.Text))
                .Append(_mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(labelColumnName: "Label", featureColumnName: "Features"));

            // Step 3: Train
            var model = pipeline.Fit(dataView);

            // Step 4: Create Prediction Engine (stored in variable for reuse)
            _predictionEngine = _mlContext.Model.CreatePredictionEngine<SentimentData, SentimentPrediction>(model);
        }
        private void btnPredict_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtInput.Text)) return;

            // Make Prediction
            var result = _predictionEngine.Predict(new SentimentData { Text = txtInput.Text });

            // Update UI with results
            string sentiment = result.Prediction ? "Positive ??" : "Negative ??";
            lblResult.Text = $"Sentiment: {sentiment} \nConfidence: {result.Probability:P2}";
        }
        private void SetupSimpleUI()
        {
            this.Text = "ML.NET Sentiment Analyzer";
            this.Size = new System.Drawing.Size(400, 300);

            txtInput = new TextBox { Top = 20, Left = 20, Width = 340, Text = "I like this code" };
            btnPredict = new Button { Top = 50, Left = 20, Width = 100, Text = "Predict" };
            lblResult = new Label { Top = 90, Left = 20, Width = 340, Height = 100, Text = "Loading model..." };

            btnPredict.Click += new EventHandler(this.btnPredict_Click);

            this.Controls.Add(txtInput);
            this.Controls.Add(btnPredict);
            this.Controls.Add(lblResult);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
