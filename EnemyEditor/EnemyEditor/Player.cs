using EnemyEditor; // Подключаем пространство имен, где лежат BigNumber и CCountdownTimer
using System;
using System.Text.Json.Serialization; // ОБЯЗАТЕЛЬНО для атрибутов [JsonInclude]

namespace Clicker
{
    public class Player
    {
        // ==================== ПОЛЯ ====================
        // Приватные поля, в которых хранятся реальные данные
        private int lvl;
        private BigNumber gold;
        private BigNumber damage;
        private double damageModifier;
        private BigNumber upgradeCost;
        private double upgradeModifier;
        private CCountdownTimer clickTimer;
        private double clickCooldown;
        private BigNumber upgradeCooldownCost;
        private double damageBoostTime = 0;
        private double originalDamage = 0;

        // ==================== СВОЙСТВА ====================
        // Атрибут [JsonInclude] говорит сериализатору: "Это свойство нужно сохранять в JSON"
        // Без него файл player_save.json будет пустым или не сохранится вовсе

        [JsonInclude]
        public int Lvl
        {
            get { return lvl; }
            private set { lvl = value; } // private set — меняем только внутри класса
        }

        [JsonInclude]
        public BigNumber Gold
        {
            get { return gold; }
            private set { gold = value; }
        }

        [JsonInclude]
        public BigNumber Damage
        {
            get { return damage; }
            private set { damage = value; }
        }

        [JsonInclude]
        public double DamageModifier
        {
            get { return damageModifier; }
            private set { damageModifier = value; }
        }

        [JsonInclude]
        public BigNumber UpgradeCost
        {
            get { return upgradeCost; }
            private set { upgradeCost = value; }
        }

        [JsonInclude]
        public double UpgradeModifier
        {
            get { return upgradeModifier; }
            private set { upgradeModifier = value; }
        }

        [JsonInclude]
        public double ClickCooldown
        {
            get { return clickCooldown; }
            private set { clickCooldown = value; }
        }

        [JsonInclude]
        public BigNumber UpgradeCooldownCost
        {
            get { return upgradeCooldownCost; }
            private set { upgradeCooldownCost = value; }
        }

        // ==================== КОНСТРУКТОР ====================
        // Этот конструктор вызывается при создании НОВОГО игрока (или при загрузке из JSON)
        public Player()
        {
            lvl = 1;
            gold = new BigNumber("0");
            damage = new BigNumber("10");
            damageModifier = 2.0;
            upgradeCost = new BigNumber("100");
            upgradeModifier = 1.2;
            clickCooldown = 1.0; // 1 секунда
            clickTimer = new CCountdownTimer(clickCooldown); // Таймер создается сразу, иначе будет NullReferenceException
            upgradeCooldownCost = new BigNumber("50");
        }

        // ==================== МЕТОДЫ ====================

        // Добавить золото (вызывается при убийстве врага)
        public void AddGold(BigNumber amount)
        {
            gold = gold + amount;
        }

        // Попытаться потратить золото (внутренний метод, вызывается при апгрейде)
        private bool TrySpendGold(BigNumber amount)
        {
            if (gold < amount)
            {
                return false;  // Не хватает золота
            }
            gold = gold - amount;
            return true;
        }

        // Попытаться улучшить урон (вызывается по кнопке Upgrade)
        public bool TryUpgrade()
        {
            if (!TrySpendGold(upgradeCost))
            {
                return false;  // Не хватает золота
            }

            lvl++; // Повышаем уровень
            RecalculateStats(); // Пересчитываем характеристики
            return true;
        }

        // Пересчитать характеристики после апгрейда
        private void RecalculateStats()
        {
            damage = damage * damageModifier; // Урон растет
            upgradeCost = CalculateNextUpgradeCost(); // Стоимость следующего апгрейда растет
        }

        // Вычислить стоимость следующего апгрейда
        private BigNumber CalculateNextUpgradeCost()
        {
            // upgradeCost = upgradeCost * (upgradeModifier * lvl)
            return upgradeCost * (upgradeModifier * lvl);
        }

        // Нанести урон (возвращает текущий урон)
        public BigNumber DealDamage()
        {
            return damage;
        }

        // Обновление таймера перезарядки (вызывается в GameTimer_Tick)
        public void Update(double delta)
        {
            clickTimer.update(delta); // Обновляем таймер перезарядки

            // Обработка временного баффа урона (из сферы)
            if (damageBoostTime > 0)
            {
                damageBoostTime -= delta;
                if (damageBoostTime <= 0)
                {
                    damage = new BigNumber(originalDamage.ToString("0")); // Возвращаем урон
                }
            }
        }

        // Можно ли кликать? (проверка перезарядки)
        public bool CanClick()
        {
            return clickTimer.isReady();
        }

        // Сбросить перезарядку после клика
        public void ResetClick()
        {
            clickTimer.reset();
        }

        // Улучшить перезарядку за золото (вызывается по кнопке Upgrade Cooldown)
        public bool TryUpgradeCooldown()
        {
            if (!TrySpendGold(upgradeCooldownCost))
            {
                return false;
            }

            clickCooldown *= 0.9; // Уменьшаем перезарядку на 10%
            if (clickCooldown < 0.2) clickCooldown = 0.2; // Минимум 0.2 сек

            clickTimer = new CCountdownTimer(clickCooldown); // Пересоздаем таймер
            upgradeCooldownCost = upgradeCooldownCost * 2.0; // Следующее улучшение дороже

            return true;
        }

        // Применить бафф урона (вызывается при клике на красную сферу)
        public void ApplyDamageBoost(double duration)
        {
            if (damageBoostTime <= 0)
            {
                originalDamage = double.Parse(damage.ToString()); // Запоминаем старый урон
                damage = damage * 2.0; // Удваиваем урон
            }
            damageBoostTime = duration; // Устанавливаем время баффа
        }
    }
}