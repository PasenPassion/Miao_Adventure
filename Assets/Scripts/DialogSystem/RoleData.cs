using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Daisy.Toolkit.DialogSystem
{
    [CreateAssetMenu(fileName = "DialogRoleData", menuName = "ScriptableObject/RoleData/DialogRoleData", order = 0)]
    public class DialogRoleData : ScriptableObject
    {
        public string[] RoleNames;
        public List<Sprite> Role1Images;
        public List<Sprite> Role2Images;
    }
}

