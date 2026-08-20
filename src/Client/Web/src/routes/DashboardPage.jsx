import { motion } from 'framer-motion';
import { FiCloud, FiUpload, FiShield, FiLogOut, FiFolder, FiList } from 'react-icons/fi';
import { useContext, useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import AuthContext from '../AuthContext.jsx';
import { getDeviceId, getPendingJobs, getDeviceSubscriptions, getUserFolders } from '../api.js';

export function DashboardPage() {
  const auth = useContext(AuthContext);
  const navigate = useNavigate();
  const [pendingJobs, setPendingJobs] = useState([]);
  const [folders, setFolders] = useState([]);
  const [subscriptions, setSubscriptions] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  const handleSignOut = () => {
    auth.logout();
    navigate('/login');
  };

  useEffect(() => {
    async function loadData() {
      if (!auth?.getAccessToken() || !auth?.getUserId()) {
        setError('Missing authentication data.');
        setLoading(false);
        return;
      }

      setLoading(true);
      setError(null);

      try {
        const deviceId = getDeviceId();
        const [jobResponse, folderResponse, subscriptionResponse] = await Promise.all([
          getPendingJobs(deviceId, auth.getAccessToken()),
          getUserFolders(auth.getUserId(), auth.getAccessToken()),
          getDeviceSubscriptions(deviceId, auth.getAccessToken()),
        ]);

        setPendingJobs(jobResponse || []);
        setFolders(folderResponse || []);
        setSubscriptions(subscriptionResponse || []);
      } catch (ex) {
        setError(ex.message || 'Unable to load dashboard data.');
      } finally {
        setLoading(false);
      }
    }

    loadData();
  }, [auth]);

  const recentJobs = pendingJobs.slice(0, 4);
  const totalSize = pendingJobs.reduce((sum, job) => sum + (job.sizeInBytes ?? 0), 0);

  return (
    <main className="page page-dashboard">
      <motion.div
        className="dashboard-shell"
        initial={{ opacity: 0, y: 16 }}
        animate={{ opacity: 1, y: 0 }}
        transition={{ duration: 0.45 }}
      >
        <div className="dashboard-header">
          <div>
            <p className="eyebrow">Signed in as</p>
            <h1>{auth?.auth?.email ?? 'Unknown User'}</h1>
            <p className="dashboard-subtitle">Monitor pending sync jobs, folder subscriptions, and active sync status.</p>
          </div>
          <button className="button button-secondary" onClick={handleSignOut}>
            <FiLogOut /> Sign out
          </button>
        </div>

        <section className="dashboard-grid">
          <InfoCard
            icon={<FiCloud />}
            title="Pending sync jobs"
            metric={loading ? 'Loading…' : String(pendingJobs.length)}
            description={`Current jobs assigned to this device. Total size ${formatBytes(totalSize)}.`}
          />
          <InfoCard
            icon={<FiFolder />}
            title="Subscribed folders"
            metric={String(subscriptions.length)}
            description="Folders this device is currently subscribed to and ready to sync."
          />
          <InfoCard
            icon={<FiShield />}
            title="Session status"
            metric={auth.isAuthenticated ? 'Active' : 'Invalid'}
            description="Access token is stored in browser local storage for this session."
          />
        </section>

        <div className="dashboard-panels">
          <section className="section-card">
            <div className="panel-header-row">
              <div>
                <h2>Pending jobs</h2>
                <p>{pendingJobs.length === 0 ? 'No active jobs for this device.' : `Showing ${recentJobs.length} of ${pendingJobs.length} jobs.`}</p>
              </div>
              <span className="badge">{pendingJobs.length} open</span>
            </div>
            {loading ? (
              <div className="panel-empty">Loading job details…</div>
            ) : error ? (
              <div className="panel-empty panel-error">{error}</div>
            ) : pendingJobs.length === 0 ? (
              <div className="panel-empty">All caught up. Your sync client has no pending work right now.</div>
            ) : (
              <div className="list-card">
                {recentJobs.map((job) => (
                  <JobRow key={job.id} job={job} />
                ))}
              </div>
            )}
          </section>

          <section className="section-card">
            <div className="panel-header-row">
              <div>
                <h2>Folder subscriptions</h2>
                <p>Server folders linked to this account.</p>
              </div>
              <span className="badge">{subscriptions.length}</span>
            </div>
            {subscriptions.length === 0 ? (
              <div className="panel-empty">No folders subscribed yet. Subscribe a folder in the Folders page.</div>
            ) : (
              <div className="list-card">
                {subscriptions.map((folder) => (
                  <FolderRow key={folder.id} folder={folder} />
                ))}
              </div>
            )}
          </section>
        </div>

        <div className="dashboard-actions">
          <div className="section-card">
            <h2>Next actions</h2>
            <div className="button-grid">
              <button className="button button-primary" onClick={() => navigate('/folders')}>
                Browse sync folders
              </button>
              <button className="button button-secondary" onClick={() => navigate('/activity')}>
                Open sync activity log
              </button>
            </div>
            <p className="panel-note">Use the folder manager and activity view to control your sync configuration.</p>
          </div>
        </div>
      </motion.div>
    </main>
  );
}

function JobRow({ job }) {
  return (
    <article className="list-item">
      <div>
        <strong>{job.relativePath}</strong>
        <p>{job.downloadUrl}</p>
      </div>
      <div className="list-item-meta">
        <span>{formatBytes(job.sizeInBytes)}</span>
      </div>
    </article>
  );
}

function FolderRow({ folder }) {
  return (
    <article className="list-item list-item--stacked">
      <div>
        <strong>{folder.folderName}</strong>
        <p>{folder.folderRelativePath}</p>
        <small>Local path: {folder.localPath}</small>
      </div>
      <div className="list-item-meta">
        <span>{folder.isSyncEnabled ? 'Active' : 'Paused'}</span>
      </div>
    </article>
  );
}

function InfoCard({ icon, title, metric, description }) {
  return (
    <motion.article
      className="info-card"
      whileHover={{ y: -5, scale: 1.01 }}
      transition={{ duration: 0.18 }}
    >
      <div className="info-card__icon">{icon}</div>
      <div>
        <h3>{title}</h3>
        <p className="info-card__metric">{metric}</p>
        <p>{description}</p>
      </div>
    </motion.article>
  );
}

function formatBytes(bytes) {
  if (bytes === 0) return '0 B';
  const sizes = ['B', 'KB', 'MB', 'GB'];
  const i = Math.floor(Math.log(bytes) / Math.log(1024));
  return `${(bytes / Math.pow(1024, i)).toFixed(1)} ${sizes[i]}`;
}
