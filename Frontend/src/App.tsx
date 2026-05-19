import { useState, useEffect } from 'react'
import { TransactionForm } from './components/TransactionForm'
import { TransactionList } from './components/TransactionList'
import { transactionService } from './services/api'
import type { Transaction, CreateTransactionRequest } from './types'

function App() {
  const [transactions, setTransactions] = useState<Transaction[]>([])
  const [loading, setLoading] = useState(true)
  const [debugError, setDebugError] = useState<string | null>(null)

  const fetchTransactions = async () => {
    try {
      setLoading(true)
      const data = await transactionService.getAll()
      setTransactions(data)
    } catch (err: any) {
      console.error('Failed to fetch transactions', err)
      setDebugError(err.message || 'Failed to connect to backend')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    fetchTransactions()
  }, [])

  const handleSave = async (req: CreateTransactionRequest) => {
    await transactionService.create(req)
    await fetchTransactions()
  }

  const handleConvert = async (id: string, currency: string) => {
    return await transactionService.convert(id, currency)
  }

  return (
    <div style={{ padding: '20px', color: 'black', background: 'white', minHeight: '100vh' }}>
      <header>
        <h1 style={{ color: '#1976d2' }}>Purchase Transactions (Live)</h1>
      </header>
      <main>
        {debugError && (
          <div style={{ padding: '10px', background: '#ffebee', color: '#c62828', marginBottom: '20px', borderRadius: '4px' }}>
            <strong>Debug Error:</strong> {debugError}
            <br/>
            Check if backend is running at https://localhost:7257
          </div>
        )}
        
        <TransactionForm 
          onSuccess={fetchTransactions} 
          onSave={handleSave} 
        />
        
        <hr style={{ margin: '20px 0' }} />
        
        {loading ? (
          <p>Loading transactions...</p>
        ) : (
          <TransactionList 
            transactions={transactions} 
            onConvert={handleConvert} 
          />
        )}
      </main>
    </div>
  )
}

export default App
