using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SpatialUIController : MonoBehaviour
{
    [Header("UI References")]
    public GameObject tabletRoot;
    public Toggle powerToggle;
    public Slider voltageSlider;
    public TMP_Text voltageValueText;
    public TMP_InputField operatorInput;
    public TMP_Text formStatusText;

    public TMP_Text wizardStepTitle;
    public TMP_Text wizardBodyText;
    public GameObject answerBtnA;
    public GameObject answerBtnB;
    public TMP_Text nextButtonText;

    [Header("Simulator Live Controls")]
    public bool showTablet = true;
    public bool setPowerOn = true;
    [Range(0, 48)] public float setVoltage = 24f;
    public string setOperatorId = "OP-31";
    public bool triggerSaveForm;
    public bool triggerResetForm;

    [Space]
    public bool triggerNextStep;
    public bool triggerAnswerCorrect;
    public bool triggerAnswerWrong;

    private int wizardStep = 1;
    private bool isTestPassed = false;
    private float startTime;

    private void Start()
    {
        startTime = Time.time;
        RenderWizardStep();
    }

    private void Update()
    {
        if (tabletRoot != null && tabletRoot.activeSelf != showTablet)
            tabletRoot.SetActive(showTablet);

        if (powerToggle != null && powerToggle.isOn != setPowerOn)
            powerToggle.isOn = setPowerOn;

        if (voltageSlider != null && !Mathf.Approximately(voltageSlider.value, setVoltage))
        {
            voltageSlider.value = setVoltage;
            voltageValueText.text = $"Напруга: {Mathf.RoundToInt(setVoltage)} В";
        }

        if (operatorInput != null && operatorInput.text != setOperatorId)
            operatorInput.text = setOperatorId;

        if (triggerSaveForm)
        {
            triggerSaveForm = false;
            OnSaveForm();
        }

        if (triggerResetForm)
        {
            triggerResetForm = false;
            setPowerOn = false;
            setVoltage = 24f;
            setOperatorId = "";
            OnResetForm();
        }

        if (triggerNextStep)
        {
            triggerNextStep = false;
            OnNextWizardStep();
        }

        if (triggerAnswerCorrect)
        {
            triggerAnswerCorrect = false;
            OnSelectAnswer(true);
        }

        if (triggerAnswerWrong)
        {
            triggerAnswerWrong = false;
            OnSelectAnswer(false);
        }
    }

    public void OnSaveForm()
    {
        string opId = string.IsNullOrWhiteSpace(operatorInput.text) ? "GUEST" : operatorInput.text;
        string state = powerToggle.isOn ? "УВІМК" : "ВИМК";
        formStatusText.text = $"Збережено: {opId} | {state} | {Mathf.RoundToInt(voltageSlider.value)} В";
    }

    public void OnResetForm()
    {
        powerToggle.isOn = false;
        voltageSlider.value = 24f;
        voltageValueText.text = "Напруга: 24 В";
        operatorInput.text = "";
        formStatusText.text = "Налаштування скинуто";
    }

    public void OnNextWizardStep()
    {
        if (wizardStep == 1)
        {
            wizardStep = 2;
            RenderWizardStep();
        }
        else if (wizardStep == 3)
        {
            wizardStep = 1;
            startTime = Time.time;
            RenderWizardStep();
        }
    }

    public void OnSelectAnswer(bool isCorrect)
    {
        isTestPassed = isCorrect;
        wizardStep = 3;
        RenderWizardStep();
    }

    private void RenderWizardStep()
    {
        if (wizardStep == 1)
        {
            wizardStepTitle.text = "Крок 1/3: Інструктаж";
            wizardBodyText.text = "Перевірте підключення модуля та натисніть «Далі».";
            answerBtnA.SetActive(false);
            answerBtnB.SetActive(false);
            nextButtonText.transform.parent.gameObject.SetActive(true);
            nextButtonText.text = "Далі";
        }
        else if (wizardStep == 2)
        {
            wizardStepTitle.text = "Крок 2/3: Контрольне питання";
            wizardBodyText.text = "Оберіть номінальну напругу стенду:";
            answerBtnA.SetActive(true);
            answerBtnB.SetActive(true);
            nextButtonText.transform.parent.gameObject.SetActive(false);
        }
        else if (wizardStep == 3)
        {
            float elapsed = Time.time - startTime;
            wizardStepTitle.text = "Крок 3/3: Результат";
            string status = isTestPassed ? "ТЕСТ ПРОЙДЕНО" : "ПОМИЛКА ВІДПОВІДІ";
            wizardBodyText.text = $"Статус: {status}\nЧас: {elapsed:F1} с";
            answerBtnA.SetActive(false);
            answerBtnB.SetActive(false);
            nextButtonText.transform.parent.gameObject.SetActive(true);
            nextButtonText.text = "Почати знову";
        }
    }
}