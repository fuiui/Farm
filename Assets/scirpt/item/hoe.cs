using UnityEngine;

public class hoe : ItemBase
{
    public GameObject farm_land;

    public override void UseItem()
    {
        Vector2 farmPosition = CalculateFarmPosition();

        if (!IsPositionOccupied(farmPosition))
        {
            player.GetComponent<Animator>().SetTrigger("farm");

            GameObject newFarmLand = Instantiate(farm_land, farmPosition, Quaternion.identity);

            // 确保耕地在正确的排序图层
            SpriteRenderer farmRenderer = newFarmLand.GetComponent<SpriteRenderer>();
            if (farmRenderer != null)
            {
                farmRenderer.sortingLayerName = "Farmland";  // 设置排序图层为耕地层
            }

            PlayHoeSound();
        }
        else
        {
            Debug.Log("该位置已有耕地或装饰物 This position already has farmland or decoration");
        }
    }

    private Vector2 CalculateFarmPosition()
    {
        // 基础位置：玩家所在的网格位置
        float baseX = Mathf.Round(player.transform.position.x / 0.16f) * 0.16f;
        float baseY = Mathf.Round(player.transform.position.y / 0.16f) * 0.16f;

        // 根据玩家朝向偏移
        return GetPlayerFacingDirection() switch
        {
            FacingDirection.Right => new Vector2(baseX + 0.16f, baseY),
            FacingDirection.Left => new Vector2(baseX - 0.16f, baseY),
            FacingDirection.Up => new Vector2(baseX, baseY + 0.16f),
            FacingDirection.Down => new Vector2(baseX, baseY - 0.16f),
            _ => new Vector2(baseX, baseY - 0.16f) // 默认向下
        };
    }

    private enum FacingDirection
    {
        Right,
        Left,
        Up,
        Down
    }

    private FacingDirection GetPlayerFacingDirection()
    {
        // 直接使用 Player 脚本中的 playerangle 枚举
        switch (player.playerangle)
        {
            case Player.angle.back:
                return FacingDirection.Up;
            case Player.angle.front:
                return FacingDirection.Down;
            case Player.angle.side:
                // 根据玩家缩放判断左右
                return player.transform.localScale.x > 0 ? FacingDirection.Right : FacingDirection.Left;
            default:
                return FacingDirection.Down;
        }
    }

    // 检查位置是否已被占用
    private bool IsPositionOccupied(Vector2 position)
    {
        float checkRadius = 0.08f;//网格大小的一半
        Collider2D[] colliders = Physics2D.OverlapCircleAll(position, checkRadius);

        foreach (Collider2D collider in colliders)
        {
            // 检查耕地
            if (collider.CompareTag("land"))
            {
                Debug.Log($"位置 {position} 已有耕地");
                return true;
            }

            // 检查装饰物
            if (collider.CompareTag("Decoration"))
            {
                Debug.Log($"位置 {position} 有装饰物: {collider.gameObject.name}");
                return true;
            }
        }
        return false;
    }

    private void PlayHoeSound()
    {
        Debug.Log("锄地操作完成，尝试播放音效");

        if (SoundManager.instance != null)
        {
            SoundManager.instance.PlayFarmingSound();
            Debug.Log("锄地音效播放成功");
        }
        else
        {
            Debug.LogError("SoundManager.instance 为 null！无法播放锄地音效");

            SoundManager manager = FindAnyObjectByType<SoundManager>();
            if (manager != null)
            {
                manager.PlayFarmingSound();
                Debug.Log("通过 FindObjectOfType 找到 SoundManager 并播放音效");
            }
        }
    }
}