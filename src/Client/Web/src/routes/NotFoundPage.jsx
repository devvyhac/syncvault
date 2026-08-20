import { Link } from 'react-router-dom';
import { motion } from 'framer-motion';

export function NotFoundPage() {
  return (
    <main className="page page-notfound">
      <motion.div
        initial={{ opacity: 0, scale: 0.95 }}
        animate={{ opacity: 1, scale: 1 }}
        transition={{ duration: 0.45 }}
        className="notfound-card"
      >
        <h1>404</h1>
        <p>There’s nothing to sync here.</p>
        <Link className="button button-secondary" to="/">Back to home</Link>
      </motion.div>
    </main>
  );
}
