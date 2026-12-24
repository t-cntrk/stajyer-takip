import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { BrowserRouter } from 'react-router-dom'
import { App } from './App'
import { OturumSaglayici } from './oturum'
import './stil.css'

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <BrowserRouter>
      <OturumSaglayici>
        <App />
      </OturumSaglayici>
    </BrowserRouter>
  </StrictMode>,
)
