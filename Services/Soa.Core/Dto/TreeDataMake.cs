
namespace Soa.Core;
public static class TreeDataMake
{
    /// <summary>
    /// 树形数据转化
    /// </summary>
    /// <param name="list">数据</param>
    /// <param name="parentId">父级id</param>
    /// <returns></returns>
    public static List<TreeModel> ToTree(this List<TreeModel> list, string parentId = "")
    {
        Dictionary<string, List<TreeModel>> childrenMap = new Dictionary<string, List<TreeModel>>();
        Dictionary<string, TreeModel> parentMap = new Dictionary<string, TreeModel>();
        List<TreeModel> res = new List<TreeModel>();

        //首先按照
        foreach (var node in list)
        {
            node.hasChildren = false;
            node.complete = true;
            // 注册子节点映射表
            if (!childrenMap.ContainsKey(node.parentId))
            {
                childrenMap.Add(node.parentId, new List<TreeModel>());
            }
            else if (parentMap.ContainsKey(node.parentId))
            {
                parentMap[node.parentId].hasChildren = true;
            }
            childrenMap[node.parentId].Add(node);
            // 注册父节点映射节点表
            parentMap.Add(node.id, node);

            // 查找自己的子节点
            if (!childrenMap.ContainsKey(node.id))
            {
                childrenMap.Add(node.id, new List<TreeModel>());
            }
            else
            {
                node.hasChildren = true;
            }
            node.ChildNodes = childrenMap[node.id];
        }

        if (string.IsNullOrEmpty(parentId))
        {
            // 获取祖先数据列表
            foreach (var item in childrenMap)
            {
                if (!parentMap.ContainsKey(item.Key))
                {
                    res.AddRange(item.Value);
                }
            }
        }
        else
        {
            if (childrenMap.ContainsKey(parentId))
            {
                return childrenMap[parentId];
            }
            else
            {
                return new List<TreeModel>();
            }
        }
        return res;
    }

    public static List<TreeArea> ToTree(this List<TreeArea> list, int parentId = 0)
    {
        Dictionary<int, List<TreeArea>> childrenMap = new Dictionary<int, List<TreeArea>>();
        Dictionary<int, TreeArea> parentMap = new Dictionary<int, TreeArea>();
        List<TreeArea> res = new List<TreeArea>();

        //首先按照
        foreach (var node in list)
        {
            //node.hasChildren = false;
            //node.complete = true;
            // 注册子节点映射表
            if (!childrenMap.ContainsKey(node.parentId))
            {
                childrenMap.Add(node.parentId, new List<TreeArea>());
            }
            //else if (parentMap.ContainsKey(node.parentId))
            //{
            //    parentMap[node.parentId].hasChildren = true;
            //}
            childrenMap[node.parentId].Add(node);
            // 注册父节点映射节点表
            parentMap.Add(node.id, node);

            // 查找自己的子节点
            if (!childrenMap.ContainsKey(node.id))
            {
                childrenMap.Add(node.id, new List<TreeArea>());
            }
            //else
            //{
            //    node.hasChildren = true;
            //}
            node.ChildNodes = childrenMap[node.id];
        }

        if (parentId == 0)
        {
            // 获取祖先数据列表
            foreach (var item in childrenMap)
            {
                if (!parentMap.ContainsKey(item.Key))
                {
                    res.AddRange(item.Value);
                }
            }
        }
        else
        {
            if (childrenMap.ContainsKey(parentId))
            {
                return childrenMap[parentId];
            }
            else
            {
                return new List<TreeArea>();
            }
        }
        return res;
    }
}
