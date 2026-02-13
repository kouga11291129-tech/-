using UnityEngine;

public class TrapMoveCircle : MonoBehaviour
{
    

    [Header("回転の動作設定")]
    [Tooltip("回転する速さ（度/秒）")]
    public float rotationSpeed = 90f;
    [Tooltip("回転中心からの距離（半径）")]
    

    void Start()
    {
        
    }

    void Update()
    {
        // 中心点が設定されていなければ何もしない
        

        // 指定された中心点の周りをZ軸を軸として回転する
        // これにより、X,Y平面での円運動が実現される
        transform.RotateAround(this.gameObject.transform.position, Vector3.forward, rotationSpeed * Time.deltaTime);
    }
}