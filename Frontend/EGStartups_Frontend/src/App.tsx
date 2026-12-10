import './App.css'
import ProductPage from './pages/marketplace/ProductPage'
import { mockProduct, mockProductDetails } from './mocks/products'

function App() {
  

  return (
    <>
      <ProductPage product={mockProductDetails} moreFromCreator={[mockProduct]}></ProductPage>
    </>
  )
}

export default App



