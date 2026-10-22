import {NavLink} from "react-router";
import Card from "../components/Card/Card";
function Home() {
  return (
    <section className="flex flex-col items-center gap-2 p-8">
      <h1 className="text-4xl font-semibold">ClaimsHub</h1>
      <p className="text-lg">Let's get you sorted!</p>
      <Card title="Free Quote" text="Discover our competitive prices and get help when you need it." buttonLabel="Get Quote" url="/getquote" />
      <Card title="File a Claim" text="File your claim online for immediate support." buttonLabel="Submit Claim" url="/createclaim" />
    </section>
  );
}

export default Home;
