import "react-datetime/css/react-datetime.css";
import Datetime from "react-datetime";
import React, { useState, useEffect } from "react";
import Logger from "../Utilities/Logger";
import { useSelector, useDispatch } from "react-redux";

function DataTimePicker(props) {
  Date.prototype.addMinutes = function (m) {
    this.setTime(this.getTime() + m * 60 * 1000);

    return this;
  };

  const { inputId, inputLabel } = props;

  const waitTime = useSelector((state) => {
    return state.ordredItem.pickupWaitTimeInMinutes;
  });

  const [initDate, setInitDate] = useState(new Date().addMinutes(waitTime));
  const [viewMode, setViewMode] = useState("time");

  var picker = React.createRef();

  const setDateTime = async (e) => {
    Logger.Log("setDateTime e", e.toDate());
    let newDate = new Date(e.toDate());
    Logger.Log("setDateTime e", newDate);
    // setInitDate(newDate);
    // ClearSalesSummary(true);
    // // Logger.Log("datetime.state.inputValue", picker.current.state.inputValue);
    // GetSaleSummary(e.toDate());
    // ClearSalesSummary(false);
  };

  return (
    <div className="md-form">
      <label className="form-label float-start">
        {inputLabel}:
        <span className="text-danger ms-3" id="datetimepickerMessage"></span>
      </label>
      <div className="input-group">
        <Datetime
          ref={picker}
          id={inputId}
          value={initDate}
          initialViewMode={viewMode}
          input={false}
          onChange={setDateTime}
        />
      </div>
    </div>
  );
}

export default DataTimePicker;
