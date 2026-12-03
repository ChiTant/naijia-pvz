using System;
using System.Linq;
using UnityEngine;
using DG.Tweening;

// 飞离象鼻后独立运动，在玩家选中的位置炸开，对中心格及相邻八格的敌人各结算一次。
public sealed class BurgerShot : MonoBehaviour
{
    private const int Damage = 1800; // 每只命中僵尸承受的伤害，护甲沿用僵尸自己的结算。
    private Cell centerCell; // 选中的目标格。
    private Vector3 start, end; // 释放点与锁定的世界落点。
    private Sprite[] pieces; // 四种飞散食材的精灵。
    private Sprite burst; // 落地时由中心向外展开的面包屑冲击圈。
    private float age, duration, height; // 离手秒数、总飞行秒数和抛物线最大抬升距离。

    // 从 held 的真实鼻尖位置复制飞行物，保留原植物的手持渲染器供下轮装填使用。
    // ingredients 是爆开食材，cell 是目标格，point 是玩家实际点击的世界坐标。
    internal static void Launch(SpriteRenderer held, Sprite[] ingredients, Sprite crumbBurst, Cell cell, Vector2 point)
    {
        SpriteRenderer flying = Instantiate(held, held.transform.position, held.transform.rotation); // 独立飞行的汉堡。
        flying.name = "BurgerShot";
        flying.transform.localScale = held.transform.lossyScale;
        flying.sortingLayerName = "Foreground";
        flying.sortingOrder = 40;
        BurgerShot shot = flying.gameObject.AddComponent<BurgerShot>(); // 本枚汉堡的轨迹与爆炸状态。
        shot.start = flying.transform.position;
        shot.end = point;
        shot.centerCell = cell;
        shot.pieces = ingredients;
        shot.burst = crumbBurst; // crumbBurst 是预制体配置的透明冲击圈。
        float distance = Vector2.Distance(shot.start, point); // 起落点距离，以世界单位计。
        shot.duration = Mathf.Clamp(0.52f + distance * 0.065f, 0.65f, 1.35f);
        shot.height = Mathf.Clamp(0.9f + distance * 0.19f, 1.3f, 2.8f);
    }

    // 沿固定抛物线翻滚；第一次落地时结算并销毁。
    private void Update()
    {
        age += Time.deltaTime;
        float t = Mathf.Clamp01(age / duration); // 从离手到触地的归一化时间。
        transform.position = Vector3.Lerp(start, end, t) + Vector3.up * (4f * height * t * (1f - t));
        transform.Rotate(0f, 0f, -420f * Time.deltaTime);
        if (t < 1f) return;
        Explode();
        Destroy(gameObject);
    }

    // anchor 所在草坪的格子按由下到上、各行由左到右排列。仅在确认范围或点击格缝时读取。
    private static Cell[][] Grid(Cell anchor) => anchor.transform.parent.GetComponentsInChildren<Cell>()
        .GroupBy(c => c.transform.position.y).OrderBy(row => row.Key)
        .Select(row => row.OrderBy(c => c.transform.position.x).ToArray()).ToArray();

    // centers 是从小到大排列的格心，index 是右侧或上方格子的索引；边缘外推半个实际格距。
    private static float Edge(float[] centers, int index)
    {
        int lower = Mathf.Clamp(index - 1, 0, centers.Length - 2); // 用于内插或外推的两格中较小者。
        return centers[lower] + (index - lower - 0.5f) * (centers[lower + 1] - centers[lower]);
    }

    // 返回 anchor 所在草坪包含世界点 position 的格子，草坪以外返回空。
    internal static Cell CellAt(Cell anchor, Vector2 position)
    {
        Cell[][] rows = Grid(anchor); // 草坪的实际行列。
        float[] ys = rows.Select(row => row[0].transform.position.y).ToArray(); // 各行格心高度。
        for (int r = 0; r < rows.Length; r++) // r 是候选行。
        {
            if (position.y < Edge(ys, r) || position.y >= Edge(ys, r + 1)) continue;
            float[] xs = rows[r].Select(c => c.transform.position.x).ToArray(); // 此行略有错位的列中心。
            for (int c = 0; c < xs.Length; c++) // c 是候选列。
                if (position.x >= Edge(xs, c) && position.x < Edge(xs, c + 1)) return rows[r][c];
        }
        return null;
    }

    // 逐行查询三列范围，以碰撞框中心归格，草坪边缘自然裁剪，避免隔格或重复命中。
    private void Explode()
    {
        Cell[][] rows = Grid(centerCell); // 实际草坪的行、列结构。
        int row = Array.FindIndex(rows, cells => Array.IndexOf(cells, centerCell) >= 0); // 中心行序号。
        int col = Array.IndexOf(rows[row], centerCell); // 中心列序号。
        float[] ys = rows.Select(cells => cells[0].transform.position.y).ToArray(); // 草坪行心高度。
        for (int r = Mathf.Max(0, row - 1); r <= Mathf.Min(rows.Length - 1, row + 1); r++) // 当前爆炸行。
        {
            float[] xs = rows[r].Select(c => c.transform.position.x).ToArray(); // 当前行各列的格心。
            Rect area = Rect.MinMaxRect(Edge(xs, Mathf.Max(0, col - 1)), Edge(ys, r),
                Edge(xs, Mathf.Min(xs.Length, col + 2)), Edge(ys, r + 1)); // 这一行覆盖的实际世界区域。
            foreach (Collider2D hit in Physics2D.OverlapBoxAll(area.center, area.size, 0f, LayerMask.GetMask("Enemy"))) // 敌方身体碰撞框。
            {
                if (!area.Contains(hit.bounds.center)) continue;
                // zombie 是碰撞体上接收伤害的僵尸组件。
                if (hit.TryGetComponent(out IZombieDamageable zombie))
                    zombie.TakeDamage(Damage);
            }
        }
        float[] columns = rows[row].Select(c => c.transform.position.x).ToArray(); // 命中行的实际格宽。
        Vector2 span = new Vector2(Edge(columns, col + 1) - Edge(columns, col), Edge(ys, row + 1) - Edge(ys, row)) * 3f; // 九格宽高。
        Scatter(span);
    }

    // span 是三列三行的世界宽高。冲击圈铺满九格，前后两层食材沿十二个方向翻滚落地。
    private void Scatter(Vector2 span)
    {
        SpriteRenderer ring = new GameObject("BurgerCrumbBurst").AddComponent<SpriteRenderer>(); // 九格范围的环形面包屑。
        ring.sprite = burst;
        ring.sortingLayerName = "Game";
        ring.sortingOrder = 65;
        ring.transform.position = end;
        Vector3 full = new Vector3(span.x / burst.bounds.size.x, span.y / burst.bounds.size.y, 1f); // 按格子宽高缩放图案。
        ring.transform.localScale = full * 0.16f;
        Sequence wave = DOTween.Sequence().SetLink(ring.gameObject); // 从落点扩展至目标格心周围并淡出。
        wave.Append(ring.transform.DOScale(full, 0.46f).SetEase(Ease.OutCubic));
        wave.Join(ring.transform.DOMove(centerCell.transform.position, 0.46f).SetEase(Ease.OutCubic));
        wave.Insert(0.26f, ring.DOFade(0f, 0.39f));
        wave.OnComplete(() => Destroy(ring.gameObject));
        int count = pieces.Length * 3; // 食材碎片总数。
        for (int i = 0; i < count; i++) // i 是本次碎片的放射方向和食材序号。
        {
            SpriteRenderer bit = new GameObject("Burger_" + pieces[i % pieces.Length].name).AddComponent<SpriteRenderer>(); // 本块食材。
            bit.sprite = pieces[i % pieces.Length];
            bit.sortingLayerName = "Foreground";
            bit.sortingOrder = 42 + i;
            bit.transform.position = end;
            float phase = (i + UnityEngine.Random.Range(-0.2f, 0.2f)) * (2f * Mathf.PI / count); // 略微错开的方向角。
            float reach = i % 3 == 0 ? 0.32f : UnityEngine.Random.Range(0.43f, 0.49f); // 内外两层占九格宽高的比例。
            Vector2 axis = new Vector2(Mathf.Cos(phase), Mathf.Sin(phase)); // 碎片往外围格飞出的方向。
            Vector3 ground = centerCell.transform.position + (Vector3)Vector2.Scale(axis, span) * (reach / Mathf.Max(Mathf.Abs(axis.x), Mathf.Abs(axis.y))); // 草坪上的碎片终点。
            bit.transform.localScale = Vector3.one * (i % 3 == 0 ? 0.47f : 0.64f);
            float life = UnityEngine.Random.Range(0.68f, 0.94f); // 碎片落地、淡出的总秒数。
            Sequence arc = DOTween.Sequence().SetLink(bit.gameObject); // 并行安排移动、翻滚和淡出。
            arc.Append(bit.transform.DOJump(ground, UnityEngine.Random.Range(0.55f, 1.20f), 1, life).SetEase(Ease.Linear));
            arc.Join(bit.transform.DORotate(new Vector3(0f, 0f, i % 2 == 0 ? 240f : -210f), life, RotateMode.FastBeyond360));
            arc.Insert(life * 0.64f, bit.DOFade(0f, life * 0.36f));
            arc.OnComplete(() => Destroy(bit.gameObject));
        }
    }
}
