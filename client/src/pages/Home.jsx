import {useEffect, useState} from "react";
import {NavLink} from "react-router";
function Home() {
  const [data, setData] = useState(null);
  useEffect(() => {
    fetchData();
  }, []);

  const fetchData = async () => {
    try {
      var res = await fetch("http://localhost:5212/WeatherForecast", {
        method: "GET",
      });
      if (res.ok) {
        var data = await res.json();
        setData(data);
        console.log(data);
      }
    } catch (e) {
      console.error("Error fetching data", e);
    }
  };

  return (
    <div>
      <h1>ClaimsHub</h1>
      <p>Let's get started!</p>
      <NavLink to="/createclaim">Submit a Claim</NavLink>
      <p>{data === null ? "Loading..." : data.length > 0 ? data[0].temperatureC : "No data"}</p>
    </div>
  );
}

export default Home;
