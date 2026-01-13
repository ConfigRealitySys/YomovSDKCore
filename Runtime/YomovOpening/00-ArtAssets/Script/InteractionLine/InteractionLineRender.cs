using System.Collections;
using UnityEngine;

public class InteractionLineRender : MonoBehaviour
{
    //生成和断裂需要管理类来做触发
    private LineRenderer _lineRenderer;
    private Material _material;
    public InteractionLineTarget target1;
    public InteractionLineTarget target2;

    private static readonly int NoiseLineRange = Shader.PropertyToID("_NoiseLineRange");
    private static readonly int ColorSwitch = Shader.PropertyToID("_ColorSwitch");
    private static readonly int AlphaRange = Shader.PropertyToID("_AlphaRange");
    private float _distance;
    private readonly float _showSpeed = 0.7f;
    private bool _hide;

    private void Awake()
    {
        _lineRenderer = GetComponent<LineRenderer>();
        _material = _lineRenderer.material;
        _lineRenderer.positionCount = 2;

    }

    private void OnEnable()
    {
        StartCoroutine(IE_Show());
        _material.SetFloat(AlphaRange, 0);
        _hide = false;
    }

    private void Update()
    {
        _lineRenderer.SetPosition(0, target1.transform.position);
        _lineRenderer.SetPosition(1, target2.transform.position);
        _distance = Vector3.Distance(target1.transform.position, target2.transform.position);
        if (_distance > InteractionLineManager.Instance.maxDistance && !_hide)
        {
            StartCoroutine(IE_Hide());
        }

        float colorSwitch = _distance;
        _distance = Mathf.Clamp01(_distance / InteractionLineManager.Instance.maxDistance);
        colorSwitch = Mathf.Clamp01(colorSwitch - InteractionLineManager.Instance.maxDistance / 2);
        _material.SetFloat(NoiseLineRange, 1 - _distance);
        _material.SetFloat(ColorSwitch, 1 - colorSwitch);
    }

    IEnumerator IE_Show()
    {
        float alpha = 0;
        while (alpha < 1)
        {
            yield return null;
            alpha += Time.deltaTime * _showSpeed;
            alpha = Mathf.Clamp01(alpha);
            _material.SetFloat(AlphaRange, alpha);
        }
    }

    IEnumerator IE_Hide()
    {
        float alpha = 1;
        while (alpha > 0)
        {
            yield return null;
            alpha -= Time.deltaTime * _showSpeed;
            alpha = Mathf.Clamp01(alpha);
            _material.SetFloat(AlphaRange, alpha);
        }

        target1.used = false;
        target2.used = false;
        Destroy(this.gameObject);
    }
}
