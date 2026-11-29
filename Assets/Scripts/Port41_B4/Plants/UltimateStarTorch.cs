using UnityEngine;

public class UltimateStarTorch : UltimateTorch
{
    protected override void Awake()
    {
        base.Awake();
        this.SetAttributeCount(120);
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (!JalaTorch.TryGetBullet(collision, this, out Bullet bullet) || bullet.hasHitTarget) return;

        int credit;
        if (bullet is Bullet_star)
        {
            if (!FireStar(bullet)) return;
            credit = 1;
        }
        else
        {
            int type = JalaTorch.TorchBulletType(bullet);
            var conversion = type switch
            {
                0 or 7 or 25 => (27, 30, 0, 1),
                26 => (27, 40, 0, 1),
                231 => (27, 0, 3, 1),
                1 => (105, 0, 3, 1),
                3 => (145, 0, 1, 3),
                8 => (109, 0, 3, 1),
                11 => (108, 0, 3, 1),
                15 => (0, 0, 0, 1),
                87 => (107, 0, 1, 1),
                93 => (239, 0, 1, 1),
                153 => (154, 30, 0, 1),
                175 => (87, 30, 0, 1),
                204 => (205, 0, 3, 1),
                _ => (-1, 0, 0, 0)
            };
            var (output, bonus, multiplier, charges) = conversion;
            if (output < 0 || !JalaTorch.ConvertBullet(bullet, this, output,
                    bonus + multiplier * bullet.Damage, output == 145 ? (int)BulletMoveWay.Track : null))
                return;
            credit = charges;
        }

        fireTimes += credit;
        int threshold = this.GetAttributeCount();
        if (Lawnf.TravelUltimate(UltiBuff.事半功倍)) threshold /= 2;
        if (fireTimes <= threshold - 10 * this.GetShootingLevel()) return;

        fireTimes = 0;
        SummonPlant();
    }

    private bool FireStar(Bullet bullet)
    {
        int output = bullet.theBulletType switch
        {
            144 or 146 or 147 or 190 or 254 or 255 => -1,
            49 => 147,
            189 => 190,
            250 => 255,
            251 => 254,
            _ => 144
        };
        return output >= 0 && JalaTorch.ConvertBullet(bullet, this, output, bullet.Damage, (int)BulletMoveWay.Track);
    }

    protected override bool SummonPlant(int dmg = 300)
    {
        if (board == null || board.createPlant == null) return false;
        for (int column = thePlantColumn + 1; column < board.columnNum; column++)
        {
            BoxType box = board.GetBoxType(column, thePlantRow);
            if (box == BoxType.Water)
                board.createPlant.SetPlant(column, thePlantRow, (int)MixData.PlantType.LilyPad);
            else if (box == BoxType.Roof)
                board.createPlant.SetPlant(column, thePlantRow, (int)MixData.PlantType.Pot);

            var spawned = board.createPlant.SetPlant(column, thePlantRow, (int)MixData.PlantType.JalaStar, allowSpecialSeed: true);
            if (spawned == null || !spawned.TryGetComponent(out Plant star)) continue;
            CreateParticle.SetParticle(ParticleType.RandomCloud, star.shadow.transform.position + Vector3.up * 0.5f, thePlantRow);
            if (this.GetLevel() > 0) star.Upgrade(this.GetLevel(), free: true);
            return true;
        }

        if (Lawnf.TravelUltimate(UltiBuff.窝红温了))
        {
            if (Lawnf.TravelAdvanced(AdvBuff.火力全开))
            {
                for (int row = 0; row < board.roadNum; row++)
                    board.boardAction.CreateFireLine(row, 1800, shake: false, fromType: thePlantType);
            }
            else
            {
                board.boardAction.CreateFireLine(thePlantRow, 1800, shake: false, fromType: thePlantType);
            }
        }
        return false;
    }
}
