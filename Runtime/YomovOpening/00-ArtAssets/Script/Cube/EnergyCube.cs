using UnityEngine;

public class EnergyCube : MonoBehaviour
{
    public float movementSpeed = 1.0f; // 控制运动速度
    public float movementAmplitude = 1.0f; // 控制运动幅度

    private Vector3 _startPosition;
    private Rigidbody _rb;
    public float pushForce = 5.0f;
    private Vector3 _target;
    private float _t; //减少噪波计算频率
    private bool _onCollision;
    private AudioSource _audioSource;

    void Start()
    {
        // 记录初始位置
        _startPosition = transform.position;
        _rb = GetComponent<Rigidbody>();
        _audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // 计算时间变量
        _t -= Time.deltaTime; //降低一下噪波计算频率

        if (_t < 0)
        {
            float time = Time.time * 0.2f;
            // 使用Perlin噪声生成偏移量
            float noiseX = Mathf.PerlinNoise(time + _startPosition.x, 0.0f) * 2.0f - 1.0f; // -1 到 1 之间
            float noiseY = Mathf.PerlinNoise(0.0f + _startPosition.y, time) * 2.0f - 1.0f; // -1 到 1 之间
            // 计算新的位置
            Vector3 noiseOffset = new Vector3(noiseX, noiseY, 0.0f) * movementAmplitude;
            _target = _startPosition + noiseOffset;
            _t = 0.1f;
            if (_onCollision)
            {
                _onCollision = false;
            }

        }

        if (!_onCollision)
        {
            //前往目标点
            transform.position = Vector3.MoveTowards(transform.position, _target, movementSpeed * Time.deltaTime);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // 检查碰撞体是否是玩家
        if (collision.gameObject.CompareTag("Player"))
        {
            // 计算推力方向
            Vector3 pushDirection = transform.position - collision.transform.position;
            pushDirection.y = 0; // 如果不想要垂直方向的推力，可以将y设置为0
            pushDirection.Normalize();
            _t = 5;
            _onCollision = true;
            // 施加推力
            _rb.AddForce(pushDirection * pushForce, ForceMode.Impulse);
            _audioSource.Play();
        }
    }
}

    
