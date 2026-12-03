using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 草坪上的一个种植格，记录种在这里的植物。
public class Cell : MonoBehaviour
{
    // 格子占用记录，成功种植时保存接收的植物实例。
    [Tooltip("该格子当前种植的植物，为空表示空地")]
    public Plant currentPlant;

    // 空格会接收手里的植物，将它移到格子中心并启用。已有植物时返回 false。
    // plant 是 HandManager 当前持有、等待落地的植物实例。
    public bool AddPlant(Plant plant)
    {
        if (currentPlant != null) return false;
        Cell right = null; // 双格植物占用同排右侧紧邻格。
        if (plant is Naielephant)
        {
            foreach (Cell candidate in transform.parent.GetComponentsInChildren<Cell>()) // 同一草坪中的候选格。
            {
                Vector3 p = candidate.transform.position; // 候选格的世界格心。
                if (Mathf.Approximately(p.y, transform.position.y) && p.x > transform.position.x &&
                    (right == null || p.x < right.transform.position.x))
                    right = candidate;
            }
            if (right == null || right.currentPlant != null) return false;
            right.currentPlant = plant;
        }
        currentPlant = plant;
        currentPlant.transform.position = right == null ? transform.position : (transform.position + right.transform.position) * 0.5f;
        plant.TransitionToEnable(this, right);
        return true;
    }
}
