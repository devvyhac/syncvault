import { motion } from 'framer-motion';
import { FiList, FiClock } from 'react-icons/fi';
import { useContext } from 'react';
import AuthContext from '../AuthContext.jsx';

const activityItems = [
  {
    id: '1',
    title: 'Sync job polling started',
    description: 'The desktop client began checking for pending jobs.',
    time: 'Just now',
  },
  {
    id: '2',
    title: 'Authentication token issued',
    description: 'Your browser session is authenticated and ready to request sync data.',
    time: 'A few seconds ago',
  },
  {
    id: '3',
    title: 'Folder list fetched',
    description: 'Loaded your subscribed folders and server folder data.',
    time: 'A few seconds ago',
  },
];

export function ActivityPage() {
  const auth = useContext(AuthContext);

  return (
    <main className="page page-activity">
      <motion.div
        className="dashboard-shell"
        initial={{ opacity: 0, y: 18 }}
        animate={{ opacity: 1, y: 0 }}
        transition={{ duration: 0.45 }}
      >
        <div className="dashboard-header">
          <div>
            <p className="eyebrow">Activity</p>
            <h1>Sync activity log</h1>
            <p className="dashboard-subtitle">Review recent sync events, authentication checkpoints, and client polling behavior.</p>
          </div>
        </div>

        <section className="section-card">
          <div className="panel-header-row">
            <div>
              <h2>Recent activity</h2>
              <p>These are the latest client-side sync events. Real job history will be added next.</p>
            </div>
            <span className="badge">{activityItems.length} entries</span>
          </div>

          <div className="list-card">
            {activityItems.map((item) => (
              <article key={item.id} className="list-item">
                <div>
                  <strong>{item.title}</strong>
                  <p>{item.description}</p>
                </div>
                <div className="list-item-meta">{item.time}</div>
              </article>
            ))}
          </div>
        </section>
      </motion.div>
    </main>
  );
}
