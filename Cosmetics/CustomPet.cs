using FungleAPI.Extensions;
using FungleAPI.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FungleAPI.Cosmetics
{
    public class CustomPet : BaseCosmetic
    {
        private Func<PetBehaviour> __createPet;
        private Func<Sprite> __previewSprite;
        public CustomPet(StringNames hatName, Func<PetBehaviour> createPet, Func<Sprite> previewSprite, Action<PreviewViewData> configurePreview = null)
            : base(hatName, configurePreview)
        {
            __createPet = createPet;
            __previewSprite = previewSprite;
        }
        public override CosmeticData CreateData() => ScriptableObject.CreateInstance<PetData>().DontUnload();
        public override void Initialize()
        {
            if (Data != null) return;

            base.Initialize();

            PetData data = Data.SafeCast<PetData>();

            Data.ProductId = GetProductId("pet");

            PetBehaviour petBehaviour = __createPet().DontDestroy();
            petBehaviour.data = data;

            SetPreview(__previewSprite());

            data.PetPrefabRef = CosmeticManager.Register(petBehaviour, $"ViewData.{Data.ProductId}");
        }
    }
}
