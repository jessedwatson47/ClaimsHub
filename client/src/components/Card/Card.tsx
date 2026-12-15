import React from "react";
import {NavLink} from "react-router";

function Card({title, text, buttonLabel, url}: {title: string; text: string; buttonLabel: string; url: string}) {
  return (
    <article className="flex flex-col gap-4 p-4 bg-accent">
      <h3 className="text-xl font-semibold text-page-bg">{title}</h3>
      <p className="tracking-wide text-base">{text}</p>
      <NavLink to={url} className="button">
        {buttonLabel}
      </NavLink>
    </article>
  );
}

export default Card;
