import { motion } from 'framer-motion';
import { FiPlus, FiFolder, FiArrowRight } from 'react-icons/fi';
import { useContext, useEffect, useState } from 'react';
import AuthContext from '../AuthContext.jsx';
import { createFolder, getUserFolders, getDeviceId, subscribeFolder } from '../api.js';

export function FolderManagementPage() {
  const auth = useContext(AuthContext);
  const [folders, setFolders] = useState([]);
  const [name, setName] = useState('');
  const [relativePath, setRelativePath] = useState('');
  const [localPaths, setLocalPaths] = useState({});
  const [loading, setLoading] = useState(true);
  const [message, setMessage] = useState('');
  const [error, setError] = useState(null);
  const [subscribeMessage, setSubscribeMessage] = useState('');
  const [subscribeError, setSubscribeError] = useState(null);

  useEffect(() => {
    async function loadFolders() {
      if (!auth?.getUserId() || !auth?.getAccessToken()) return;
      setLoading(true);
      setError(null);

      try {
        const folderResponse = await getUserFolders(auth.getUserId(), auth.getAccessToken());
        setFolders(folderResponse || []);
      } catch (ex) {
        setError(ex.message || 'Unable to load folders.');
      } finally {
        setLoading(false);
      }
    }

    loadFolders();
  }, [auth]);

  const handleCreateFolder = async (event) => {
    event.preventDefault();
    setMessage('Creating folder...');
    setError(null);

    if (!name.trim() || !relativePath.trim()) {
      setError('Name and path are required.');
      setMessage('');
      return;
    }

    try {
      const newFolder = await createFolder(auth.getUserId(), name.trim(), relativePath.trim(), auth.getAccessToken());
      setFolders((current) => [newFolder, ...current]);
      setName('');
      setRelativePath('');
      setMessage('Folder created successfully.');
    } catch (ex) {
      setError(ex.message || 'Unable to create folder.');
      setMessage('');
    }
  };

  const handleSubscribe = async (folderId) => {
    const localPath = localPaths[folderId]?.trim();
    setSubscribeMessage('Subscribing folder...');
    setSubscribeError(null);

    if (!localPath) {
      setSubscribeError('Local path is required to subscribe this folder.');
      setSubscribeMessage('');
      return;
    }

    try {
      await subscribeFolder(
        auth.getUserId(),
        folderId,
        getDeviceId(),
        localPath,
        auth.getAccessToken()
      );
      setSubscribeMessage('Folder subscribed to this device successfully.');
      setLocalPaths((current) => ({ ...current, [folderId]: '' }));
    } catch (ex) {
      setSubscribeError(ex.message || 'Unable to subscribe folder.');
      setSubscribeMessage('');
    }
  };

  return (
    <main className="page page-folders">
      <motion.div
        className="dashboard-shell"
        initial={{ opacity: 0, y: 18 }}
        animate={{ opacity: 1, y: 0 }}
        transition={{ duration: 0.45 }}
      >
        <div className="dashboard-header">
          <div>
            <p className="eyebrow">Folder management</p>
            <h1>Manage sync folders</h1>
            <p className="dashboard-subtitle">Create sync folders and review the folders assigned to your account.</p>
          </div>
        </div>

        <section className="section-card">
          <div className="panel-header-row">
            <div>
              <h2>Create a new sync folder</h2>
              <p>Register a new server folder name and relative path for sync.</p>
            </div>
            <span className="badge">{folders.length} folders</span>
          </div>

          <form className="folder-form" onSubmit={handleCreateFolder}>
            <label>
              <span>Folder name</span>
              <input value={name} onChange={(e) => setName(e.target.value)} required />
            </label>
            <label>
              <span>Relative path</span>
              <input value={relativePath} onChange={(e) => setRelativePath(e.target.value)} required />
            </label>
            <button className="button button-primary" type="submit">
              <FiPlus /> Create folder
            </button>
            <div className="auth-message">{message || error}</div>
          </form>
        </section>

        <section className="section-card">
          <div className="panel-header-row">
            <div>
              <h2>Registered folders</h2>
              <p>These folders are available for subscription on your devices.</p>
            </div>
            <span className="badge">{folders.length}</span>
          </div>
          {loading ? (
            <div className="panel-empty">Loading folders…</div>
          ) : folders.length === 0 ? (
            <div className="panel-empty">No folders registered yet.</div>
          ) : (
            <div className="list-card">
              {folders.map((folder) => (
                <article key={folder.id} className="list-item list-item--stacked">
                  <div>
                    <strong>{folder.name}</strong>
                    <p>{folder.relativePath}</p>
                  </div>
                  <div className="folder-subscribe-form">
                    <input
                      placeholder="Local path on this device"
                      value={localPaths[folder.id] || ''}
                      onChange={(e) => setLocalPaths((current) => ({ ...current, [folder.id]: e.target.value }))}
                    />
                    <button className="button button-secondary" type="button" onClick={() => handleSubscribe(folder.id)}>
                      Subscribe <FiArrowRight />
                    </button>
                  </div>
                </article>
              ))}
            </div>
          )}
          {(subscribeMessage || subscribeError) && (
            <div className={`panel-empty ${subscribeError ? 'panel-error' : ''}`}>
              {subscribeMessage || subscribeError}
            </div>
          )}
        </section>
      </motion.div>
    </main>
  );
}
