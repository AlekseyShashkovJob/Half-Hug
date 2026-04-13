using UnityEngine;

public class ChopMaster : MonoBehaviour
{
    public static ChopMaster Instance;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void SpawnHalves(ItemTile fruit, int leftColumn, int rightColumn, float spawnY)
    {
        ItemPool.Instance.ReturnFruit(fruit);

        ItemData data = fruit.Data;
        int halfValue = data.value;

        RectTransform gridRoot = OrchardGrid.Instance.gridRoot;

        if (leftColumn == rightColumn)
        {
            leftColumn = Mathf.Max(leftColumn - 1, 0);
            rightColumn = Mathf.Min(rightColumn + 1, OrchardGrid.Instance.width - 1);
        }

        float leftX = OrchardGrid.Instance.GetCellAnchoredPosition(leftColumn, 0).x;
        float rightX = OrchardGrid.Instance.GetCellAnchoredPosition(rightColumn, 0).x;

        int? leftTargetRow = FindFreeRow(leftColumn);
        int? rightTargetRow = FindFreeRow(rightColumn);

        if (!leftTargetRow.HasValue || !rightTargetRow.HasValue)
        {
            GameCore.GameManager.Instance.GameOver();
            return;
        }

        Vector2 originalSize = GetOriginalSpriteSize(data);
        Vector2 halfSize = OrchardGrid.Instance.FitHalfSizeInCell(originalSize);

        ItemHalf leftHalf = ItemPool.Instance.GetHalf();
        leftHalf.Initialize(data.leftHalfSprite, data.fullSprite, halfValue, data);

        RectTransform rtLeft = leftHalf.GetComponent<RectTransform>();
        rtLeft.SetParent(gridRoot, false);
        rtLeft.localScale = Vector3.one;
        rtLeft.localRotation = Quaternion.identity;
        rtLeft.sizeDelta = halfSize;
        rtLeft.anchoredPosition = new Vector2(leftX, spawnY);

        leftHalf.gameObject.SetActive(true);

        leftHalf.StartFall(() =>
        {
            bool result = OrchardGrid.Instance.PlaceHalfFruit(leftHalf);
            if (!result)
                GameCore.GameManager.Instance.GameOver();
        }, leftColumn, leftTargetRow.Value);

        ItemHalf rightHalf = ItemPool.Instance.GetHalf();
        rightHalf.Initialize(data.rightHalfSprite, data.fullSprite, halfValue, data);

        RectTransform rtRight = rightHalf.GetComponent<RectTransform>();
        rtRight.SetParent(gridRoot, false);
        rtRight.localScale = Vector3.one;
        rtRight.localRotation = Quaternion.identity;
        rtRight.sizeDelta = halfSize;
        rtRight.anchoredPosition = new Vector2(rightX, spawnY);

        rightHalf.gameObject.SetActive(true);

        rightHalf.StartFall(() =>
        {
            bool result = OrchardGrid.Instance.PlaceHalfFruit(rightHalf);
            if (!result)
                GameCore.GameManager.Instance.GameOver();
        }, rightColumn, rightTargetRow.Value);
    }

    private int? FindFreeRow(int column)
    {
        for (int y = 0; y < OrchardGrid.Instance.height; y++)
        {
            if (OrchardGrid.Instance.GetHalfFruitAt(column, y) == null &&
                OrchardGrid.Instance.GetFruitAt(column, y) == null)
                return y;
        }

        if (OrchardGrid.Instance.GetHalfFruitAt(column, OrchardGrid.Instance.height) == null &&
            OrchardGrid.Instance.GetFruitAt(column, OrchardGrid.Instance.height) == null)
            return OrchardGrid.Instance.height;

        return null;
    }

    private Vector2 GetOriginalSpriteSize(ItemData data)
    {
        if (data == null || data.fullSprite == null)
            return new Vector2(OrchardGrid.Instance.CellWidth, OrchardGrid.Instance.CellHeight);

        Sprite sp = data.fullSprite;
        return new Vector2(sp.rect.width, sp.rect.height);
    }
}