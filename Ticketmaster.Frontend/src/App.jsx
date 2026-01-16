import React, { useState } from 'react';
import axios from 'axios';
import { FileSpreadsheet, Download, Loader2, CheckCircle, AlertCircle } from 'lucide-react';

const API_URL = "http://localhost:5049/api/SellerReport/create-report";

function App() {
  const [formData, setFormData] = useState({
    email: '',
    month: 'January',
    sendEmail: true
  });
  const [status, setStatus] = useState('idle'); // 'idle', 'loading', 'success', 'error'

  const handleDownload = async (e) => {
    e.preventDefault();
    setStatus('loading');

    try {
      const response = await axios.post(API_URL, formData, {
        responseType: 'blob',
      });

      const contentDisposition = response.headers['content-disposition'];
      let fileName = 'Report.xlsx';

      if (contentDisposition) {
        const fileNameMatch = contentDisposition.match(/filename="?(.+?)"?(;|$)/);
        if (fileNameMatch && fileNameMatch[1]) {
          fileName = fileNameMatch[1];
        }
      }

      const url = window.URL.createObjectURL(new Blob([response.data]));
      const link = document.createElement('a');
      link.href = url;

      link.setAttribute('download', fileName);

      document.body.appendChild(link);
      link.click();

      link.remove();
      window.URL.revokeObjectURL(url);
      setStatus('success');
      setTimeout(() => setStatus('idle'), 4000);
    } catch (error) {
      console.error("Download error:", error);
      setStatus('error');
    }
  };

  return (
    <div style={styles.container}>
      <div style={styles.card}>
        <header style={styles.header}>
          <FileSpreadsheet color="#026cdf" size={32} />
          <h1 style={styles.title}>Seller Payout Report</h1>
        </header>

        <form onSubmit={handleDownload} style={styles.form}>
          {/* Email */}
          <div style={styles.fieldGroup}>
            <label style={styles.label}>Email</label>
            <input
              type="text"
              required
              style={styles.input}
              placeholder="Enter email..."
              value={formData.email}
              onChange={(e) => setFormData({ ...formData, email: e.target.value })}
            />
          </div>

          {/* Month */}
          <div style={styles.fieldGroup}>
            <label style={styles.label}>Invoice month</label>
            <select
              style={styles.input}
              value={formData.month}
              onChange={(e) => setFormData({ ...formData, month: e.target.value })}
            >
              <option value="January">January</option>
              <option value="February">February</option>
              <option value="March">March</option>
              <option value="April">April</option>
              <option value="May">May</option>
              <option value="June">June</option>
              <option value="July">July</option>
              <option value="August">August</option>
              <option value="September">September</option>
              <option value="October">October</option>
              <option value="November">November</option>
              <option value="December">December</option>
            </select>
          </div>
          {/* 3. Send email */}
          <div style={styles.checkboxGroup}>
            <input
              type="checkbox"
              id="isActive"
              checked={formData.sendEmail}
              onChange={(e) => setFormData({ ...formData, sendEmail: e.target.checked })}
            />
            <label htmlFor="isActive" style={styles.checkboxLabel}>
              Send copy to email
            </label>
          </div>

          <button
            type="submit"
            disabled={status === 'loading'}
            style={status === 'loading' ? styles.btnDisabled : styles.btn}
          >
            {status === 'loading' ? <Loader2 className="animate-spin" size={20} /> : <Download size={20} />}
            {status === 'loading' ? 'Generating...' : 'Generate Excel'}
          </button>

          {status === 'success' && (
            <p style={styles.successMsg}><CheckCircle size={16} /> Download started!</p>
          )}
          {status === 'error' && (
            <p style={styles.errorMsg}><AlertCircle size={16} /> API Error - Check Console</p>
          )}
        </form>
      </div>
    </div>
  );
}

const styles = {
  container: { minHeight: '100vh', width: '100vw', backgroundColor: '#f0f2f5', display: 'flex', alignItems: 'center', justifyContent: 'center', fontFamily: 'Arial, sans-serif' },
  card: { backgroundColor: 'white', padding: '32px', borderRadius: '12px', boxShadow: '0 8px 30px rgba(0,0,0,0.12)', width: '75%', maxWidth: '600px' },
  header: { display: 'flex', alignItems: 'center', gap: '12px', marginBottom: '24px', borderBottom: '1px solid #eee', paddingBottom: '16px' },
  title: { fontSize: '20px', fontWeight: '700', color: '#1a1a1a', margin: 0 },
  form: { display: 'flex', flexDirection: 'column', gap: '18px' },
  fieldGroup: { display: 'flex', flexDirection: 'column', gap: '6px' },
  label: { fontSize: '13px', fontWeight: '600', color: '#555' },
  input: { padding: '10px', border: '1px solid #ccc', borderRadius: '6px', fontSize: '15px', outline: 'none' },
  checkboxGroup: { display: 'flex', alignItems: 'center', gap: '10px', padding: '8px 0' },
  checkboxLabel: { fontSize: '14px', color: '#333', cursor: 'pointer' },
  btn: { display: 'flex', alignItems: 'center', justifyContent: 'center', gap: '8px', backgroundColor: '#026cdf', color: 'white', padding: '12px', border: 'none', borderRadius: '6px', fontSize: '16px', fontWeight: '600', cursor: 'pointer' },
  btnDisabled: { display: 'flex', alignItems: 'center', justifyContent: 'center', gap: '8px', backgroundColor: '#999', color: 'white', padding: '12px', border: 'none', borderRadius: '6px', fontSize: '16px', cursor: 'not-allowed' },
  successMsg: { color: '#2e7d32', fontSize: '14px', fontWeight: '600', textAlign: 'center', display: 'flex', alignItems: 'center', justifyContent: 'center', gap: '4px' },
  errorMsg: { color: '#d32f2f', fontSize: '14px', fontWeight: '600', textAlign: 'center', display: 'flex', alignItems: 'center', justifyContent: 'center', gap: '4px' }
};

export default App