using System.Collections.Generic;

namespace DH.UNet
{
    internal partial class WebSocketService
    {
        private readonly Dictionary<string, WebSocketConnection> connections = new Dictionary<string, WebSocketConnection>();

        /// <summary>
        /// TODO 处理函数重入问题
        /// </summary>
        private void NetworkLoop()
        {
            UpdateConnections();
        }
        
        private void UpdateConnections()
        {
            foreach (var connection in connections)
            {
                connection.Value.Update();
            }
        }
        
        #region Utility
        
        private IUNetConnection GetConnection(string uniqueIdentifier)
        {
            connections.TryGetValue(uniqueIdentifier, out var connection);
            return connection;
        }

        private void AddConnection(string uniqueIdentifier, WebSocketConnection connection)
        {
            connections.Add(uniqueIdentifier, connection);
        }

        private void RemoveConnection(string uniqueIdentifier)
        {
            connections.Remove(uniqueIdentifier);
        }

        private void ShutdownAllConnections()
        {
            foreach (var connection in connections)
            {
                connection.Value.Close();
            }

            connections.Clear();
        }
        
        #endregion

    }
}