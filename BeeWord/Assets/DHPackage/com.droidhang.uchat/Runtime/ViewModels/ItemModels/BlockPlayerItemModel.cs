using DH.UIFramework.Observables;
using DH.UIFramework.Commands;

namespace DH.UChat
{
    public class BlockPlayerItemModel : ObservableObject
    {
        public ICommand UnblockCmd => unblockCmd;
        public long Id => id;

        public RoleDigestDataModel RoleDigest => roleDigest;

        private RoleDigestDataModel roleDigest;
        private long id;
        private SimpleCommand unblockCmd;

        public BlockPlayerItemModel(long id, ChatViewModel ownerVM)
        {
            this.id = id;
            roleDigest = ChatDataCacheManager.Instance.GetDigest(id);

            unblockCmd = new SimpleCommand(() =>
            {
                ownerVM.UnBlockPlayer(id, null);
                ownerVM.ChatAdapter.PlayClickSound();
            });
        }

        public void Release()
        {
            
        }
    }
}
