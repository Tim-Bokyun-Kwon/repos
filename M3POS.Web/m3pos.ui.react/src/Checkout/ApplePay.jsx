import React, { useState, useEffect } from "react";
import { useSelector, useDispatch } from "react-redux";

function ApplePay() {
  const appId = useSelector((state) => {
    return state.ordredItem.appId;
  });
  const locationId = useSelector((state) => {
    return state.ordredItem.locationId;
  });

  useEffect(async function () {
    async function initializeApplePay(payments) {
      const paymentRequest = buildPaymentRequest(payments);
      const applePay = await payments.applePay(paymentRequest);
      // Note: You do not need to `attach` applePay.
      return applePay;
    }

    function buildPaymentRequest(payments) {
      return payments.paymentRequest({
        countryCode: "CA",
        currencyCode: "CAD",
        total: {
          amount: "1.00",
          label: "Total",
        },
      });
    }

    let applePay;
    try {
      applePay = await initializeApplePay(payments);
    } catch (e) {
      console.error("Initializing Apple Pay failed", e);
      // There are a number of reason why Apple Pay may not be supported
      // (e.g. Browser Support, Device Support, Account). Therefore you should handle
      // initialization failures, while still loading other applicable payment methods.
    }

    if (applePay) {
      const applePayButton = document.getElementById("apple-pay-button");
      applePayButton.addEventListener("click", async function (event) {
        await handlePaymentMethodSubmission(event, applePay);
      });
    }
  });

  return (
    <div
      id="apple-pay-button"
      className="btn btn-primary col-lg-4"
      type="button"
    ></div>
  );
}

export default ApplePay;
