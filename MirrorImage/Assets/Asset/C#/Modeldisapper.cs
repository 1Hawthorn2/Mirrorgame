using UnityEngine;

public class Modeldisappear : MonoBehaviour
{
    [Header("灯光设置")]
    [SerializeField] private Light spotLight; // 关联的射灯
    [SerializeField] private float lightRangeMargin = 0.5f; // 灯光范围容差

    [Header("模型设置")]
    [SerializeField] private GameObject houseModel; // 正常显示的模型
    [SerializeField] private GameObject hiddenHouseModel; // 被照射时显示的模型

    private void Start()
    {
        // 自动获取关联模型（如果未手动指定）
        if (houseModel == null) houseModel = this.gameObject;

        // 初始状态设置
        if (houseModel != null) houseModel.SetActive(true);
        if (hiddenHouseModel != null) hiddenHouseModel.SetActive(false);
    }

    private void Update()
    {
        if (spotLight == null || hiddenHouseModel == null) return;

        // 计算模型到灯光的距离
        float distance = Vector3.Distance(transform.position, spotLight.transform.position);

        // 计算灯光照射角度
        Vector3 lightDir = (transform.position - spotLight.transform.position).normalized;
        float angle = Vector3.Angle(lightDir, spotLight.transform.forward);

        // 判断是否在照射范围内
        bool isLit = distance <= (spotLight.range + lightRangeMargin) &&
                    angle <= (spotLight.spotAngle / 2f);

        // 切换模型显示状态
        if (houseModel != null) houseModel.SetActive(!isLit);
        hiddenHouseModel.SetActive(isLit);
    }

    // 在编辑器中可视化照射范围（可选）
    private void OnDrawGizmosSelected()
    {
        if (spotLight != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(spotLight.transform.position, spotLight.range);
        }
    }
}

