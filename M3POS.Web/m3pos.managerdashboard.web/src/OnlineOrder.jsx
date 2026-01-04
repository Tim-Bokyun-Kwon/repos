import "../node_modules/bootstrap/dist/css/bootstrap.min.css";
import "bootstrap-icons/font/bootstrap-icons.css";
import { useSelector, useDispatch } from "react-redux";
import React, { useState, useEffect } from "react";
import AppConsts from "./App_Consts";
import Dropdown from "react-bootstrap/Dropdown";
import DropdownButton from "react-bootstrap/DropdownButton";

function OnlineOrder(props) {
  const userInfo = useSelector((state) => {
    return state.ordredItem.userInfo;
  });

  const [onlineState, setOnlineState] = useState(true);

  const doLoadOnliseState = async () => {
    const encodedStoreId = encodeURIComponent(AppConsts.STORE_ID);
    let targetUrl = `${AppConsts.API_URL_BASE}/ManagerDashboard/GetOnlineOrderState?storeId=${encodedStoreId}&userKey=${userInfo.userKey}`;
    let respone = await fetch(targetUrl);
    let jsonData = await respone.json();
    setOnlineState(jsonData);
  };

  doLoadOnliseState();

  const OnlineStateUpdate = async (stateRequested) => {
    const encodedStoreId = encodeURIComponent(AppConsts.STORE_ID);
    let targetUrl = `${AppConsts.API_URL_BASE}/ManagerDashboard/ActivateOnlineOrder?storeId=${encodedStoreId}&userKey=${userInfo.userKey}&activate=${stateRequested}`;
    let respone = await fetch(targetUrl);
    setOnlineState(stateRequested);
  };

  const currentState = onlineState ? "Active" : "Inactive";
  return (
    <div className="home_Wraper">
      <div className="text-start mb-3 ms-3">
        <label>Current Online Order State:</label>
        <span className="ms-3">{currentState}</span>
      </div>
      <div className="input-group mb-3">
        <DropdownButton
          id="dropdown-basic-button"
          title="Update State"
          onSelect={OnlineStateUpdate}
        >
          <Dropdown.Item eventKey={"true"}>Activate</Dropdown.Item>
          <Dropdown.Item eventKey={"false"}>Deactivate</Dropdown.Item>
        </DropdownButton>
      </div>
    </div>
  );
}

export default OnlineOrder;
