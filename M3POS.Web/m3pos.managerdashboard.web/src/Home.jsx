import "../node_modules/bootstrap/dist/css/bootstrap.min.css";
import "bootstrap-icons/font/bootstrap-icons.css";
import React, { useState, useEffect } from "react";
import "react-datetime/css/react-datetime.css";
import Datetime from "react-datetime";
import Logger from "./Utilities/Logger";
import { useSelector, useDispatch } from "react-redux";
import AppConsts from "./App_Consts";

function Home(props) {
  const [isDaily, setDateOption] = useState(true);
  const [viewMode, setViewMode] = useState("days");
  const [initDate, setInitDate] = useState(new Date());
  const [summaryData, setSummaryData] = useState({});
  const userInfo = useSelector((state) => {
    return state.ordredItem.userInfo;
  });

  var picker = React.createRef();

  const GetSaleSummary = async (targetDate) => {
    const encodedStoreId = encodeURIComponent(AppConsts.STORE_ID);
    let mode = "Daily";
    if (!isDaily) mode = "Monthly";

    let targetUrl = `${AppConsts.API_URL_BASE}/ManagerDashboard/GetSalesInfo?storeId=${encodedStoreId}&userKey=${userInfo.userKey}&targetDate=${targetDate}&dateOption=${mode}`;

    let respone = await fetch(targetUrl);
    let jsonData = await respone.json();
    Logger.Log("GetSaleSummary:", jsonData);
    setSummaryData(jsonData);
  };

  const ClearSalesSummary = (isHidden) => {
    var summary = document.getElementsByClassName("salesSummary");
    Logger.Log("ClearSalesSummary summary", summary);
    if (summary) {
      for (let idx = 0; idx < summary.length; idx++) {
        let element = summary[idx];
        if (isHidden) {
          element.classList.add("d-none");
        } else {
          element.classList.remove("d-none");
        }
      }
    }
  };

  const setDateTime = async (e) => {
    Logger.Log("setDateTime e", e.toDate());
    let newDate = new Date(e.toDate());
    Logger.Log("setDateTime e", newDate);
    setInitDate(newDate);
    ClearSalesSummary(true);
    // Logger.Log("datetime.state.inputValue", picker.current.state.inputValue);
    GetSaleSummary(e.toDate());
    ClearSalesSummary(false);
  };

  const onDateOptionChanged = (event) => {
    Logger.Log("onDateOptionChanged", event.target.value);
    let newOption = event.target.value === "Daily";
    setDateOption(newOption);
    if (newOption) {
      picker.current.navigate("days");
    } else {
      picker.current.navigate("months");
    }
  };

  const GenerateArraryData = (data) => {
    let result = [];
    for (let key in data) {
      let temp = {};
      temp.Key = key;
      temp.Value = data[key];
      result.push(temp);
    }

    return result;
  };

  const GenerateRowData = (data) => {
    let arrayDesult = GenerateArraryData(data);
    return arrayDesult.map((item) => {
      return (
        <tr key={item.Key}>
          <th scope="row" className="col-8">
            {item.Key}
          </th>
          <th className="col-4">${item.Value.toFixed(2)}</th>
        </tr>
      );
    });
  };

  Logger.Log("Summary data", summaryData);
  var summaryView = <div></div>;
  if (summaryData.SalesTotal != undefined) {
    Logger.Log("Summary summaryData.SalesTotal", summaryData.SalesTotal);
    summaryView = (
      <div className="salesSummary ms-3">
        <table className="SummaryTable text-start col-lg-4 col-xs-12">
          <tbody>
            <tr>
              <th scope="row" className="col-8">
                Sales Total
              </th>
              <th className="col-4">${summaryData.SalesTotal.toFixed(2)}</th>
            </tr>
            <tr>
              <th scope="row">Cash Total</th>
              <th>${summaryData.CashTotal.toFixed(2)}</th>
            </tr>
            <tr>
              <th scope="row">HST Total</th>
              <th>${summaryData.HSTTotal.toFixed(2)}</th>
            </tr>
            {GenerateRowData(summaryData.DeliverySalesLookup)}
            <tr>
              <th scope="row">Tips before 3:00pm</th>
              <th>${summaryData.TipB.toFixed(2)}</th>
            </tr>
            <tr>
              <th scope="row">Tips after 3:00pm</th>
              <th>${summaryData.TipA.toFixed(2)}</th>
            </tr>
          </tbody>
        </table>
      </div>
    );
  }

  return (
    <div className="home_Wraper">
      <div className="paymentPlace mb-3 ms-3">
        <div className="form-check">
          <input
            className="form-check-input"
            type="radio"
            name="flexRadioDefault"
            id="daily"
            value="Daily"
            checked={isDaily}
            onChange={onDateOptionChanged}
          />
          <label className="form-check-label float-start" htmlFor="daily">
            Daily
          </label>
        </div>
        <div className="form-check">
          <input
            className="form-check-input"
            type="radio"
            name="flexRadioDefault"
            id="monthly"
            value="Monthly"
            checked={!isDaily}
            onChange={onDateOptionChanged}
          />
          <label className="form-check-label float-start" htmlFor="monthly">
            Monthly
          </label>
        </div>
      </div>
      <div className="col-lg-3 col-xs-12 ms-3">
        <Datetime
          ref={picker}
          value={initDate}
          initialViewMode={viewMode}
          input={false}
          onChange={setDateTime}
        />
      </div>
      <br></br>
      {summaryView}
    </div>
  );
}

export default Home;
