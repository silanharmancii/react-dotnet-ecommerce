import { useEffect, useState } from "react";

import Header from "./Header";
import ProductList from "./ProductList";
import { Container, CssBaseline } from "@mui/material";
import type { IProduct } from "../model/IProduct";

function App() {
  const [products, setProducts] = useState<IProduct[]>([]);

  useEffect(() => {
    fetch("http://localhost:5291/api/products")
    .then(response => response.json())
    .then(data => setProducts(data));
  }, []);
  
  return (
    <>
      <CssBaseline />
      <Header />
      <Container>
        <ProductList products={products} />
      </Container>
    </>
  )
}

export default App
