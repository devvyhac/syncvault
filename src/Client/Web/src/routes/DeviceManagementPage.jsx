import { motion } from 'framer-motion';
import { FiSmartphone, FiRefreshCw, FiTrash2, FiPlus } from 'react-icons/fi';
import { useContext, useEffect, useState } from 'react';
import AuthContext from '../AuthContext.jsx';
import { getDeviceId, getUserDevices, registerDevice, renameDevice, deactivateDevice } from '../api.js';

export function DeviceManagementPage() {
  const auth = useContext(AuthContext);
  const [devices, setDevices] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [editing, setEditing] = useState(null);
  const [newName, setNewName] = useState('');
  const [registerName, setRegisterName] = useState('');
  const [registerOS, setRegisterOS] = useState(navigator.platform || 'Web Browser');
  const [registerMessage, setRegisterMessage] = useState('');
  const [registerError, setRegisterError] = useState(null);

  useEffect(() => {
    async function loadDevices() {
      if (!auth?.getUserId() || !auth?.getAccessToken()) return;
      setLoading(true);
      setError(null);

      try {
        const deviceResponse = await getUserDevices(auth.getUserId(), auth.getAccessToken());
        setDevices(deviceResponse || []);
      } catch (ex) {
        setError(ex.message || 'Unable to load devices.');
      } finally {
        setLoading(false);
      }
    }

    loadDevices();
  }, [auth]);

  const handleRename = async (deviceId) => {
    if (!newName.trim()) return;
    try {
      await renameDevice(auth.getUserId(), deviceId, newName.trim(), auth.getAccessToken());
      setDevices((current) => current.map((device) => device.id === deviceId ? { ...device, name: newName.trim() } : device));
      setEditing(null);
      setNewName('');
    } catch (ex) {
      setError(ex.message || 'Unable to rename device.');
    }
  };

  const handleDeactivate = async (deviceId) => {
    try {
      await deactivateDevice(auth.getUserId(), deviceId, auth.getAccessToken());
      setDevices((current) => current.map((device) => device.id === deviceId ? { ...device, isActive: false } : device));
    } catch (ex) {
      setError(ex.message || 'Unable to deactivate device.');
    }
  };

  const handleRegisterDevice = async (event) => {
    event.preventDefault();
    setRegisterMessage('Registering device...');
    setRegisterError(null);

    if (!registerName.trim()) {
      setRegisterError('A device name is required.');
      setRegisterMessage('');
      return;
    }

    try {
      const deviceIdentifier = getDeviceId();
      const device = await registerDevice(
        auth.getUserId(),
        registerName.trim(),
        deviceIdentifier,
        registerOS.trim() || 'Web Browser',
        auth.getAccessToken()
      );
      setDevices((current) => [device, ...current]);
      setRegisterName('');
      setRegisterMessage('Device registered successfully.');
    } catch (ex) {
      setRegisterError(ex.message || 'Unable to register device.');
      setRegisterMessage('');
    }
  };

  return (
    <main className="page page-devices">
      <motion.div
        className="dashboard-shell"
        initial={{ opacity: 0, y: 18 }}
        animate={{ opacity: 1, y: 0 }}
        transition={{ duration: 0.45 }}
      >
        <div className="dashboard-header">
          <div>
            <p className="eyebrow">Devices</p>
            <h1>Manage connected devices</h1>
            <p className="dashboard-subtitle">View and update registered devices that can sync with your account.</p>
          </div>
        </div>

        <section className="section-card">
          <div className="panel-header-row">
            <div>
              <h2>Register a new device</h2>
              <p>Register this browser or another device so it can receive sync jobs.</p>
            </div>
            <span className="badge">Register</span>
          </div>

          <form className="folder-form" onSubmit={handleRegisterDevice}>
            <label>
              <span>Device name</span>
              <input value={registerName} onChange={(e) => setRegisterName(e.target.value)} required />
            </label>
            <label>
              <span>Operating system</span>
              <input value={registerOS} onChange={(e) => setRegisterOS(e.target.value)} />
            </label>
            <button className="button button-primary" type="submit">
              <FiPlus /> Register device
            </button>
            <div className="auth-message">{registerMessage || registerError}</div>
          </form>
        </section>

        <section className="section-card">
          <div className="panel-header-row">
            <div>
              <h2>Registered devices</h2>
              <p>These devices are able to sync with your account and receive pending jobs.</p>
            </div>
            <span className="badge">{devices.length}</span>
          </div>

          {loading ? (
            <div className="panel-empty">Loading devices…</div>
          ) : error ? (
            <div className="panel-empty panel-error">{error}</div>
          ) : devices.length === 0 ? (
            <div className="panel-empty">No devices registered yet.</div>
          ) : (
            <div className="list-card">
              {devices.map((device) => (
                <article key={device.id} className="list-item">
                  <div>
                    <strong>{device.name}</strong>
                    <p>{device.operatingSystem}</p>
                  </div>
                  <div className="list-item-meta device-actions">
                    {device.isActive ? 'Active' : 'Inactive'}
                    <button className="button button-secondary" onClick={() => setEditing(device.id)}>
                      <FiRefreshCw /> Rename
                    </button>
                    <button className="button button-secondary" onClick={() => handleDeactivate(device.id)}>
                      <FiTrash2 /> Disable
                    </button>
                  </div>
                </article>
              ))}
            </div>
          )}

          {editing && (
            <form className="folder-form" onSubmit={(e) => { e.preventDefault(); handleRename(editing); }}>
              <label>
                <span>New device name</span>
                <input value={newName} onChange={(e) => setNewName(e.target.value)} />
              </label>
              <button className="button button-primary" type="submit">
                <FiSmartphone /> Save name
              </button>
            </form>
          )}
        </section>
      </motion.div>
    </main>
  );
}
