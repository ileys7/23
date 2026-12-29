using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class TrainingHwatuMemorize : TrainingReachScene
{
    [SerializeField] private Texture2D[] pictures;
    [SerializeField] private GameObject board;
    [SerializeField] private RawImage[] slots;
    [SerializeField] private RawImage[] choices;
    [SerializeField] private BoxCollider actionButton;
    [SerializeField] private TMP_Text actionLabel;
    [SerializeField] private TMP_Text instruction;

    private enum Phase { Memorize, Reveal, Answer }
    private Phase _phase;
    private int _slotCount;
    private int _choiceCount;
    private int _filled;
    private readonly int[] _placed = new int[5];
    private readonly int[] _order = new int[5];
    private BoxCollider[] _targets;
    private float _nextTouch;

    public override ETrainingType TrainingType => ETrainingType.HwatuMemorize;

    protected override void OnInit()
    {
        base.OnInit();
        _targets = new BoxCollider[choices.Length];
        for (int i = 0; i < choices.Length; i++)
            _targets[i] = choices[i].GetComponent<BoxCollider>();
        board.SetActive(false);
    }

    protected override void OnStartTraining() { }

    protected override void OnStartQuestion()
    {
        var difficulty = TrainingManager.Instance.Difficulty;
        _slotCount = difficulty == EDifficulty.Easy ? 2 : difficulty == EDifficulty.Normal ? 3 : 5;
        _choiceCount = Mathf.Min(_slotCount + 1, choices.Length);
        _filled = 0;
        _phase = Phase.Memorize;
        _nextTouch = Time.time + 0.5f;
        board.SetActive(true);
        instruction.text = "왼쪽부터 화투 그림의 순서를 기억하세요";
        actionLabel.text = "다 외웠어요";
        actionButton.gameObject.SetActive(true);

        // Sample without replacement, then shuffle the answer row independently.
        for (int i = 0; i < _choiceCount; i++)
        {
            int j = Random.Range(i, pictures.Length);
            (pictures[i], pictures[j]) = (pictures[j], pictures[i]);
            _order[i] = i;
        }
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].transform.parent.gameObject.SetActive(i < _slotCount);
            slots[i].transform.parent.localPosition = new Vector3((i - (_slotCount - 1) * 0.5f) * 152, 100, 0);
            slots[i].texture = i < _slotCount ? pictures[i] : null;
            slots[i].enabled = true;
            choices[i].transform.parent.gameObject.SetActive(false);
            choices[i].transform.parent.localPosition = new Vector3((i - (_choiceCount - 1) * 0.5f) * 152, -120, 0);
        }
    }

    private IEnumerator RevealChoices()
    {
        _phase = Phase.Reveal;
        actionButton.gameObject.SetActive(false);
        yield return new WaitForSeconds(2f);
        if (IsEnding || !IsProgressQuestion)
            yield break;

        for (int i = 0; i < _slotCount; i++)
            slots[i].enabled = false;
        for (int i = 0; i < _choiceCount; i++)
        {
            int j = Random.Range(i, _choiceCount);
            (_order[i], _order[j]) = (_order[j], _order[i]);
            choices[i].texture = pictures[_order[i]];
            choices[i].transform.parent.gameObject.SetActive(true);
            choices[i].gameObject.SetActive(true);
        }
        instruction.text = "기억한 순서대로 아래 화투를 선택하세요";
        actionLabel.text = "한 장 되돌리기";
        _phase = Phase.Answer;
    }

    protected override void Touch(Vector3 position)
    {
        if (Time.time < _nextTouch)
            return;

        if (Near(actionButton, position))
        {
            Select(actionButton);
            return;
        }
        for (int i = 0; i < _choiceCount; i++)
        {
            if (Near(_targets[i], position))
            {
                Select(_targets[i]);
                return;
            }
        }
    }

    private static bool Near(BoxCollider target, Vector3 position)
    {
        return target.gameObject.activeInHierarchy &&
               (target.ClosestPoint(position) - position).sqrMagnitude <= 0.025f * 0.025f;
    }

    protected override void Select(Collider target)
    {
        if (!target.gameObject.activeInHierarchy || _phase == Phase.Reveal)
            return;

        _nextTouch = Time.time + 0.35f;
        if (target == actionButton)
        {
            if (_phase == Phase.Memorize)
                StartCoroutine(RevealChoices());
            else if (_filled > 0)
            {
                _filled--;
                slots[_filled].enabled = false;
                choices[_placed[_filled]].gameObject.SetActive(true);
                actionButton.gameObject.SetActive(_filled > 0);
            }
            return;
        }

        int index = System.Array.IndexOf(_targets, target);
        if (_phase != Phase.Answer || index < 0 || index >= _choiceCount)
            return;

        _placed[_filled] = index;
        slots[_filled].texture = choices[index].texture;
        slots[_filled].enabled = true;
        choices[index].gameObject.SetActive(false);
        _filled++;
        if (_filled < _slotCount)
        {
            actionButton.gameObject.SetActive(true);
            return;
        }

        bool correct = true;
        for (int i = 0; i < _slotCount; i++)
            correct &= _order[_placed[i]] == i;

        board.SetActive(false);
        SetQuestionResult(correct);
    }

    protected override void OnEndQuestion() => board.SetActive(false);
    protected override void OnEndTraining() => board.SetActive(false);
}
