using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public struct NamedColor
{
    public string name;
    public Color color;
}

public enum InteractionMode
{
    Gameplay,
    Rotate,
    Move,
    Scale,
    Recolor
}

public class GameManager : MonoBehaviour
{
    [Header("Visuel des cubes")]
public float cubeBaseScale = 0.1f;      // taille de départ (~10 cm)
public float cubeSpreadRadius = 0.25f;  // rayon de dispersion autour de la zone (25 cm)

    public static GameManager Instance { get; private set; }

    [Header("Gameplay")]
    public int cubesPerRound = 5;
    public GameObject cubePrefab;
    public Transform playArea; // laissé vide dans l'inspector, rempli par code

    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI bestScoreText;
    public TextMeshProUGUI objectiveText;
    public TextMeshProUGUI modeText;

    [Header("Colors")]
    public List<NamedColor> possibleColors = new List<NamedColor>();

    private List<CubeBehaviour> cubes = new List<CubeBehaviour>();
    private int currentScore = 0;
    private int bestScore = 0;
    private NamedColor currentTarget;
    private InteractionMode currentMode = InteractionMode.Gameplay;

    public InteractionMode CurrentMode => currentMode;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        bestScore = PlayerPrefs.GetInt("BestScore", 0);
        UpdateScoreUI();
        UpdateModeText();

        if (objectiveText != null)
            objectiveText.text = "Scanne une surface puis touche le plane pour placer la zone de jeu";
    }

    public void OnPlayAreaPlaced(Transform area)
    {
        Debug.Log("GameManager : OnPlayAreaPlaced");
        playArea = area;
        StartRound();
    }

    private void ClearCubes()
    {
        foreach (var c in cubes)
        {
            if (c != null)
                Destroy(c.gameObject);
        }
        cubes.Clear();
    }

    private void StartRound()
    {
        Debug.Log("GameManager : StartRound");

        if (playArea == null)
        {
            Debug.LogWarning("playArea null");
            return;
        }

        ClearCubes();

        if (possibleColors.Count == 0)
        {
            Debug.LogWarning("possibleColors vide");
            if (objectiveText != null)
                objectiveText.text = "Ajoute des couleurs dans le GameManager";
            return;
        }

        currentTarget = possibleColors[Random.Range(0, possibleColors.Count)];

        if (objectiveText != null)
            objectiveText.text = "Trouve le cube " + currentTarget.name.ToUpper();
if (currentMode == InteractionMode.Gameplay)
{
    ShowHelpForMode();
}

        // 1 cube cible
        CreateCube(currentTarget);

        // autres cubes aléatoires
        for (int i = 1; i < cubesPerRound; i++)
        {
            NamedColor color = possibleColors[Random.Range(0, possibleColors.Count)];
            CreateCube(color);
        }

        if (objectiveText != null)
            objectiveText.text += "\nCubes : " + cubes.Count;
    
    }

    private void CreateCube(NamedColor color)
{
    if (playArea == null)
    {
        Debug.LogWarning("CreateCube : playArea null");
        return;
    }

    // Valeurs de secours si tu mets 0 dans l’inspector
    float baseScale = (cubeBaseScale <= 0.01f) ? 0.1f : cubeBaseScale;
    float spread    = (cubeSpreadRadius <= 0.01f) ? 0.25f : cubeSpreadRadius;

    // Position aléatoire autour de la playArea dans un disque
    Vector2 randomCircle = Random.insideUnitCircle * spread;
    Vector3 right   = playArea.right;
    Vector3 forward = playArea.forward;
    Vector3 offset  = right * randomCircle.x + forward * randomCircle.y;

    // On les pose un peu au-dessus du plan pour éviter qu’ils “fusionnent”
    Vector3 spawnPos = playArea.position + offset + Vector3.up * 0.03f;

    GameObject go = Instantiate(cubePrefab, spawnPos, Quaternion.identity, playArea);

    // Taille de départ
    go.transform.localScale = Vector3.one * baseScale;

    CubeBehaviour cube = go.GetComponent<CubeBehaviour>();
    if (cube != null)
    {
        cube.Init(color);
        cubes.Add(cube);
    }
}


    private void UpdateScoreUI()
    {
        if (scoreText != null) scoreText.text = "Score : " + currentScore;
        if (bestScoreText != null) bestScoreText.text = "Meilleur : " + bestScore;
    }

    private void UpdateModeText()
    {
        if (modeText == null) return;

        string label = "";
        switch (currentMode)
        {
            case InteractionMode.Gameplay: label = "Mode : Jeu"; break;
            case InteractionMode.Rotate:   label = "Mode : Rotation"; break;
            case InteractionMode.Move:     label = "Mode : Déplacement"; break;
            case InteractionMode.Scale:    label = "Mode : Échelle"; break;
            case InteractionMode.Recolor:  label = "Mode : Couleur"; break;
        }

        modeText.text = label;
    }

 public void OnCubeTapped(CubeBehaviour cube)
{
    switch (currentMode)
    {
        case InteractionMode.Gameplay:
            HandleGameplayTap(cube);
            break;

        case InteractionMode.Rotate:
            // Rotation bien visible (quart de tour)
            cube.transform.Rotate(0f, 90f, 0f);
            break;

        case InteractionMode.Move:
            // Déplacement franc, vers l'avant du cube
            cube.transform.position += cube.transform.forward * 0.15f;
            break;

        case InteractionMode.Scale:
            // Grossit clairement à chaque tap
            cube.transform.localScale *= 1.3f;
            break;

        case InteractionMode.Recolor:
            // Change complètement de couleur
            ApplyRandomColor(cube);
            break;
    }
}
private void ShowHelpForMode()
{
    if (objectiveText == null) return;

    switch (currentMode)
    {
        case InteractionMode.Gameplay:
            objectiveText.text = "Mode JEU : tape sur le cube " + currentTarget.name.ToUpper() + " pour marquer un point.";
            break;

        case InteractionMode.Rotate:
            objectiveText.text = "Mode ROTATION : tape sur un cube pour le faire tourner.";
            break;

        case InteractionMode.Move:
            objectiveText.text = "Mode DÉPLACER : tape sur un cube pour le faire avancer.";
            break;

        case InteractionMode.Scale:
            objectiveText.text = "Mode ÉCHELLE : tape sur un cube pour le faire GRANDIR.";
            break;

        case InteractionMode.Recolor:
            objectiveText.text = "Mode COULEUR : tape sur un cube pour changer sa couleur.";
            break;
    }
}


    private void HandleGameplayTap(CubeBehaviour cube)
    {
        if (cube.ColorName == currentTarget.name)
        {
            currentScore++;

            if (currentScore > bestScore)
            {
                bestScore = currentScore;
                PlayerPrefs.SetInt("BestScore", bestScore);
                PlayerPrefs.Save();
            }

            UpdateScoreUI();

            if (objectiveText != null)
                objectiveText.text = "Bravo ! +1 point";

            cube.PlaySuccessFX();

            CancelInvoke(nameof(StartRound));
            Invoke(nameof(StartRound), 1.0f);
        }
        else
        {
            if (objectiveText != null)
                objectiveText.text = "Raté ! Ce n'est pas " + currentTarget.name;

            cube.PlayErrorFX();
        }
    }

    private void ApplyRandomColor(CubeBehaviour cube)
    {
        if (possibleColors.Count == 0) return;
        NamedColor newColor = possibleColors[Random.Range(0, possibleColors.Count)];
        cube.Init(newColor);
    }

    // Boutons (si tu veux les garder)
   public void SetModeGameplay()
{
    currentMode = InteractionMode.Gameplay;
    UpdateModeText();
    ShowHelpForMode();
}

public void SetModeRotate()
{
    currentMode = InteractionMode.Rotate;
    UpdateModeText();
    ShowHelpForMode();
}

public void SetModeMove()
{
    currentMode = InteractionMode.Move;
    UpdateModeText();
    ShowHelpForMode();
}

public void SetModeScale()
{
    currentMode = InteractionMode.Scale;
    UpdateModeText();
    ShowHelpForMode();
}

public void SetModeRecolor()
{
    currentMode = InteractionMode.Recolor;
    UpdateModeText();
    ShowHelpForMode();
}

    public void ResetScore()
    {
        currentScore = 0;
        UpdateScoreUI();
    }
}
