using UnityEngine;
using Ink.Runtime;

public class DialogueHandler : MonoBehaviour
{
    [SerializeField] private TextAsset _inkAsset;

    private Story _inkStory;

    private void Awake()
    {
        _inkStory = new Story(_inkAsset.text);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
