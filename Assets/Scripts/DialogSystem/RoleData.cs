using System.Collections.Generic;
using UnityEngine;

namespace Daisy.Toolkit.DialogSystem
{
    /// <summary>
    /// 角色数据类
    /// </summary>
    [CreateAssetMenu(fileName = "DialogRoleData", menuName = "ScriptableObject/RoleData/DialogRoleData", order = 0)]
    public class DialogRoleData : ScriptableObject
    {
        //A~G人物，I插图，P旁白
        public string[] RoleNames;
        public List<Sprite> Role1Images;
        public List<Sprite> Role2Images;
        public List<Sprite> Role3Images;
        public TextAsset[] TextContent;
        public Sprite[] illustrations;

    }
}
