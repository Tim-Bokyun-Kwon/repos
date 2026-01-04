import "./App.css";
import "../node_modules/bootstrap/dist/css/bootstrap.min.css";
import "bootstrap-icons/font/bootstrap-icons.css";
import React, { useState, useEffect } from "react";
import loobapbapIamge from "./images/LooBapBap_logo1-4.jpg";
import { BrowserRouter as Router, Route, Routes } from "react-router-dom";
import CategoryMenu from "./Categories/CategoryMenu";
import { Provider } from "react-redux";
import OrderedItemStore from "../src/Slices/OrderedItemStore";
import UserInfo from "./Users/UserInfo";
import { CookiesProvider } from "react-cookie";
import Home from "./Home";
import OnlineOrder from "./OnlineOrder";

function App() {
  const [categories, setCategory] = useState([]);

  useEffect(() => {
    loadCategory();
  }, []);
  var menuId = 1;
  const loadCategory = async () => {
    let homeItem = `{"PKEY":"-1","CAT_ID":"-1","CAT_Name":"Dashboard","CAT_DESC":"Dashboard"}`;
    let OnlineOrderItem = `{"PKEY":"100","CAT_ID":"100","CAT_Name":"OnliderOrder","CAT_DESC":"Online Order"}`;
    let newData = [homeItem, OnlineOrderItem];
    setCategory(newData);
  };

  return (
    <CookiesProvider>
      <Router>
        <Provider store={OrderedItemStore}>
          <div className="App" style={{ width: "98%", maxHeight: "95%" }}>
            <div className="row">
              <div className="col-sm-2 col-lg-2">
                <img
                  src={loobapbapIamge}
                  alt="LooBapBap Logo"
                  width="100%"
                  style={{ maxWidth: "180px" }}
                />
              </div>
              <div className="col-sm-2 col-lg-7"></div>
              <div className="col-sm-8 col-lg-3 float-right">
                <UserInfo />
              </div>
            </div>

            <div className="row">
              <div className="col-sm-3 col-lg-2 CatContainer">
                {categories.map((item) => {
                  let jsonItem = JSON.parse(item);
                  return (
                    <CategoryMenu
                      key={jsonItem.CAT_ID}
                      CatName={jsonItem.CAT_Name}
                      CatDisplay={jsonItem.CAT_DESC}
                      Id={jsonItem.CAT_ID}
                    />
                  );
                })}
              </div>
              <div className="col-sm-9 col-lg-10">
                <Routes>
                  <Route exact path="/OnliderOrder" element={<OnlineOrder />} />
                  <Route exact path="/Dashboard" element={<Home />} />
                  <Route exact path="/" element={<Home />} />
                </Routes>
              </div>
            </div>
            <div className="row copyRight_Wrap">
              <div className="contact">(519) 883-4747</div>
              <div className="location">
                280 Lester St Unit 104, Waterloo, ON N2L 0G2
              </div>
              <div className="copyRight">
                © 2024 LOOBAPBAP INC. All Rights Reserved.
              </div>
            </div>
          </div>
          <script type="javascript"></script>
        </Provider>
      </Router>
    </CookiesProvider>
  );
}

export default App;
