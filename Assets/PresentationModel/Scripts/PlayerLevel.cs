using System;
using UniRx;

namespace Lessons.Architecture.PM
{
    public sealed class PlayerLevel
    {
        public IReactiveProperty<int> CurrentLevel = new ReactiveProperty<int>(1);
        public IReactiveProperty<int> CurrentExperience = new ReactiveProperty<int>(0);

        public int RequiredExperience
        {
            get { return 100 * (this.CurrentLevel.Value + 1); }
        }

        public void AddExperience(int range)
        {
            var xp = Math.Min(this.CurrentExperience.Value + range, this.RequiredExperience);
            this.CurrentExperience.Value = xp;
        }

        public void LevelUp()
        {
            if (this.CanLevelUp())
            {
                this.CurrentExperience.Value = 0;
                this.CurrentLevel.Value++;
            }
        }

        public bool CanLevelUp()
        {
            return this.CurrentExperience.Value == this.RequiredExperience;
        }
    }
}