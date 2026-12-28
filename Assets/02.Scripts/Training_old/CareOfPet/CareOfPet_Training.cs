using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UniRx;

public class CareOfPet_Training : TrainingBase
{
    public enum ETrainingState
    {
        None,
        Feed,
        Snack,
        Ball,
        Interaction
    }

    [SerializeField]
    private Pet[] _pets;
    [SerializeField]
    private TrainingObjectPour _feed;
    [SerializeField]
    private TrainingObject _ball;
    [SerializeField]
    private TrainingObject _rattle;
    [SerializeField]
    private TrainingObject _gum;
    [SerializeField]
    private Transform _playerPetTrans;
    [SerializeField]
    private Transform _petSpawnTrans;
    [SerializeField]
    private ObjectTrigger _objectTrigger;
    [SerializeField]
    private BoxCollider _moveArea;
    [SerializeField]
    private UI_PetSelect _uiPetSelect;
    [SerializeField]
    private CareOfPetTutorial _tutorial;
    [SerializeField]
    private AudioClip _audio_bgm;

    private Pet _pet;

    public TrainingObjectPour Feed => _feed;
    public TrainingObject Ball => _ball;
    public TrainingObject Gum => _gum;
    public TrainingObject Rattle => _rattle;
    public Transform PlayerPetTrans => _playerPetTrans;
    public Pet pet => _pet;
    public BoxCollider MoveArea => _moveArea;

    public static CareOfPet_Training GetInstance()
    {
        return Instance as CareOfPet_Training;
    }

    private void Start()
    {
        //_pet = FindObjectOfType<Pet>();

        _uiPetSelect.gameObject.SetActive(false);

        _objectTrigger.EventTriggerEnter += OnEventTriggerEnter;
        _objectTrigger.EventTriggerExit += OnEventTriggerExit;

        Observable.Timer(System.TimeSpan.FromSeconds(1f)).Subscribe(_ =>
        {
            StartTraining();
        }).AddTo(this);

        Observable.Timer(System.TimeSpan.FromSeconds(5f)).Subscribe(_ =>
        {
            CloseGuideUI();
            _uiPetSelect.gameObject.SetActive(true);
        }).AddTo(this);

        // BGM
        if (_audio_bgm != null)
        {
            AudioSource bgmAudio = SoundManager.Instance.PlaySoundLoop(_audio_bgm, PlayerController.transform.position);
            bgmAudio.transform.SetParent(PlayerController.transform);
        }
    }

    public void SelectPet(int index)
    {
        _pet = Instantiate(_pets[index], _petSpawnTrans.position, _petSpawnTrans.rotation);

        _tutorial.Open();
    }

    public Vector3 GetRandomMovePosition()
    {
        Vector3 pos = Vector3.zero;
        pos.x = Random.Range(_moveArea.bounds.min.x, _moveArea.bounds.max.x);
        pos.y = Random.Range(_moveArea.bounds.min.y, _moveArea.bounds.max.y);
        pos.z = Random.Range(_moveArea.bounds.min.z, _moveArea.bounds.max.z);
        return pos;
    }

    private void OnEventTriggerEnter(ObjectTrigger trigger, Collider other)
    {
        if (other.gameObject.GetComponent<FeedItem>() != null)
        {
            Destroy(other.gameObject);
            return;
        }

        PetObject obj = other.GetComponent<PetObject>();
        if (obj == null)
            return;

        obj.IsInsideBasket = true;
    }

    private void OnEventTriggerExit(ObjectTrigger trigger, Collider other)
    {
        PetObject obj = other.GetComponent<PetObject>();
        if (obj == null)
            return;

        obj.IsInsideBasket = false;
    }
}
